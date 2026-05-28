import { existsSync, readFileSync, readdirSync, statSync } from "node:fs";
import path from "node:path";

const root = process.cwd();
const pluginRoot = "Nop.Plugin.Payments.MakePay";
const requiredFiles = [
  `${pluginRoot}/Nop.Plugin.Payments.MakePay.csproj`,
  `${pluginRoot}/plugin.json`,
  `${pluginRoot}/MakePayDefaults.cs`,
  `${pluginRoot}/MakePayPaymentSettings.cs`,
  `${pluginRoot}/MakePayPaymentProcessor.cs`,
  `${pluginRoot}/Services/MakePayCheckoutClient.cs`,
  `${pluginRoot}/Controllers/PaymentMakePayController.cs`,
  `${pluginRoot}/Components/PaymentInfoViewComponent.cs`,
  `${pluginRoot}/Models/ConfigurationModel.cs`,
  `${pluginRoot}/Infrastructure/DependencyRegistrar.cs`,
  `${pluginRoot}/Infrastructure/RouteProvider.cs`,
  `${pluginRoot}/Views/Admin/Configure.cshtml`,
  `${pluginRoot}/Views/Public/PaymentInfo.cshtml`,
  "README.md",
  "CHANGELOG.md",
  "LICENSE",
  "SECURITY.md",
  "CONTRIBUTING.md",
  "docs/ROADMAP.md",
  "docs/REPOSITORY_PROTECTION.md",
  "docs/BUILD_IN_NOPCOMMERCE.md"
];

const forbiddenPatterns = [
  new RegExp("Jo" + "zef\\s+Voj" + "tas", "i"),
  new RegExp("orange" + "btc", "i"),
  new RegExp("vc" + "p_[A-Za-z0-9]+"),
  new RegExp("sb" + "p_[A-Za-z0-9]+"),
  new RegExp("Payments" + "2025", "i")
];

function fail(message) {
  console.error(`validate: ${message}`);
  process.exitCode = 1;
}

for (const file of requiredFiles) {
  if (!existsSync(path.join(root, file))) {
    fail(`missing ${file}`);
  }
}

const descriptor = JSON.parse(readFileSync(path.join(root, `${pluginRoot}/plugin.json`), "utf8"));
if (descriptor.SystemName !== "Payments.MakePay") {
  fail("plugin.json SystemName must be Payments.MakePay");
}
if (!descriptor.SupportedVersions?.includes("4.90")) {
  fail("plugin.json must support nopCommerce 4.90");
}
if (descriptor.FileName !== "Nop.Plugin.Payments.MakePay.dll") {
  fail("plugin.json FileName must match plugin assembly");
}

const csproj = readFileSync(path.join(root, `${pluginRoot}/Nop.Plugin.Payments.MakePay.csproj`), "utf8");
for (const expected of ["<TargetFramework>net9.0</TargetFramework>", "Nop.Core.csproj", "Nop.Services.csproj", "Nop.Web.Framework.csproj"]) {
  if (!csproj.includes(expected)) {
    fail(`csproj missing ${expected}`);
  }
}

const processor = readFileSync(path.join(root, `${pluginRoot}/MakePayPaymentProcessor.cs`), "utf8");
for (const expected of ["BasePlugin", "IPaymentMethod", "PaymentMethodType.Redirection", "PostProcessPaymentAsync"]) {
  if (!processor.includes(expected)) {
    fail(`payment processor missing ${expected}`);
  }
}

const controller = readFileSync(path.join(root, `${pluginRoot}/Controllers/PaymentMakePayController.cs`), "utf8");
for (const expected of ["Webhook", "HMACSHA256", "FixedTimeEquals", "MarkOrderAsPaidAsync"]) {
  if (!controller.includes(expected)) {
    fail(`webhook controller missing ${expected}`);
  }
}

function listFiles(directory) {
  const files = [];
  for (const entry of readdirSync(directory)) {
    if ([".git", "bin", "obj", "node_modules"].includes(entry)) {
      continue;
    }
    const absolute = path.join(directory, entry);
    const relative = path.relative(root, absolute);
    const stat = statSync(absolute);
    if (stat.isDirectory()) {
      files.push(...listFiles(absolute));
    } else {
      files.push(relative);
    }
  }
  return files;
}

for (const file of listFiles(root)) {
  const body = readFileSync(path.join(root, file), "utf8");
  for (const pattern of forbiddenPatterns) {
    if (pattern.test(body)) {
      fail(`${file} contains forbidden pattern ${pattern}`);
    }
  }
}

if (process.exitCode) {
  process.exit();
}

console.log("validate: nopCommerce plugin metadata and safety checks passed");
