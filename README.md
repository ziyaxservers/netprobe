# netprobe

Async TCP port + service scanner. Written in C#.

## Features

- async/await TCP connect scanning with a concurrency cap
- service hints + banner grabbing (HTTP/Redis probes)
- JSON output; split into Program/Scanner/Ports (.NET 8)

## Build

```
dotnet build -c Release
```

## Usage

```
dotnet run -- example.com
dotnet run -- 10.0.0.0/24 -p top
dotnet run -- host -p 1-1000 -o out.json
```

## Requirements

.NET 8 SDK.

## Scope / ethics

A security tool — only use it against systems you own or are explicitly authorised to test.

## Credits & license

Reworked from [PhilipMur/C-Sharp-Multi-Threaded-Port-Scanner](https://github.com/PhilipMur/C-Sharp-Multi-Threaded-Port-Scanner) by Philip Murray,
used under the MIT License (kept in `LICENSE`). This version is a substantial
rewrite — restructured into multiple files/packages with new features — and significant
new code is Copyright (c) 2026, released under the same MIT License.
