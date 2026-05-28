# Build In nopCommerce

This repository is intended to live under `src/Plugins/Payments.MakePay` inside a nopCommerce 4.90 source checkout.

Expected host layout:

```text
nopCommerce/
  Libraries/
    Nop.Core/
    Nop.Data/
    Nop.Services/
  Presentation/
    Nop.Web/
    Nop.Web.Framework/
  src/Plugins/Payments.MakePay/
    Nop.Plugin.Payments.MakePay/
```

Build from the nopCommerce solution after adding the plugin project. The plugin copies `plugin.json` and Razor views into `Presentation/Nop.Web/Plugins/Payments.MakePay`.
