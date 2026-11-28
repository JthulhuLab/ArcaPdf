# ArcaPdf

[![CI](https://github.com/JthulhuLab/ArcaPdf/actions/workflows/ci.yml/badge.svg)](https://github.com/JthulhuLab/ArcaPdf/actions/workflows/ci.yml)

A .NET library that generates the legal PDF for electronic invoices already approved by
ARCA (Argentina's tax authority, formerly AFIP), including the QR code and the mandatory legends.

> **Status:** early development. Not usable yet.

## Scope

ArcaPdf takes the data of an invoice that already has its CAE and returns a compliant PDF.
It does **not** talk to ARCA: requesting the CAE is up to your existing integration.

## Installation

_Coming soon._

## Usage

_Coming soon._

## Building

Requires the .NET 8 and .NET 10 SDKs.

```sh
dotnet build
dotnet test
```

## License

[MIT](LICENSE)
