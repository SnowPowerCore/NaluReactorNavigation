# Third-Party Notices

This project, **Nalu.Reactor.Navigation**, uses a number of open-source libraries.
We gratefully acknowledge their authors and include the relevant license information below.

The exact version of each dependency is pinned in [`Directory.Packages.props`](Directory.Packages.props)
(Central Package Management). Versions below reflect the pins at the time of writing; consult
`Directory.Packages.props` for the authoritative list.

---

## Runtime dependencies

These libraries ship in the `NaluNavigation.Reactor` NuGet package and are required at runtime.

### Microsoft.Maui.Controls

- **Version:** 9.0.x
- **License:** MIT License
- **Project:** https://github.com/dotnet/maui
- **Copyright:** © .NET Foundation and Contributors

> Excerpt — MIT License

```
The MIT License (MIT)

Copyright (c) .NET Foundation and Contributors

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

### Reactor.Maui (MauiReactor)

- **Version:** 3.0.x
- **License:** MIT License
- **Project:** https://github.com/adospace/reactorui-maui
- **Copyright:** © Angelo (adospace)

> Excerpt — MIT License

```
MIT License

Copyright (c) Angelo (adospace)

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

### Microsoft.Extensions.DependencyInjection.Abstractions

- **Version:** 9.0.x
- **License:** MIT License
- **Project:** https://github.com/dotnet/runtime
- **Copyright:** © .NET Foundation and Contributors

### Microsoft.Extensions.Logging.Abstractions

- **Version:** 9.0.x
- **License:** MIT License
- **Project:** https://github.com/dotnet/runtime
- **Copyright:** © .NET Foundation and Contributors

> Full MIT License text as shown under *Microsoft.Maui.Controls* above.

---

## Sample-app-only dependencies

These are used by `sample/` for demo purposes and are **not** required to consume the library.

### Microsoft.Extensions.Logging.Console

- **Version:** 9.0.x
- **License:** MIT License
- **Project:** https://github.com/dotnet/runtime
- **Copyright:** © .NET Foundation and Contributors

---

## Test-only dependencies

These are used by `tests/` and are **not** shipped with the library.

### xunit.v3 & xunit.runner.visualstudio

- **License:** MIT License
- **Project:** https://github.com/xunit/xunit
- **Copyright:** © .NET Foundation and Contributors

> Excerpt — MIT License

```
Copyright (c) .NET Foundation and Contributors

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

### Microsoft.NET.Test.Sdk

- **License:** MIT License
- **Project:** https://github.com/microsoft/vstest
- **Copyright:** © Microsoft Corporation

### NSubstitute

- **License:** BSD-3-Clause License
- **Project:** https://nsubstitute.github.io/
- **Copyright:** © NSubstitute contributors

> Excerpt — BSD 3-Clause License

```
Copyright (c) NSubstitute contributors

Redistribution and use in source and binary forms, with or without
modification, are permitted provided that the following conditions are met:

1. Redistributions of source code must retain the above copyright notice, this
   list of conditions and the following disclaimer.

2. Redistributions in binary form must reproduce the above copyright notice,
   this list of conditions and the following disclaimer in the documentation
   and/or other materials provided with the distribution.

3. Neither the name of the copyright holder nor the names of its contributors
   may be used to endorse or promote products derived from this software
   without specific prior written permission.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS"
AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE
IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE
DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT HOLDER OR CONTRIBUTORS BE LIABLE
FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL
DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR
SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER
CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY,
OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE
OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
```

### NSubstitute.Analyzers.CSharp

- **License:** MIT License
- **Project:** https://github.com/nsubstitute/NSubstitute.Analyzers
- **Copyright:** © NSubstitute contributors

### FluentAssertions

- **License:** Apache License 2.0
- **Project:** https://fluentassertions.com/
- **Copyright:** © FluentAssertions contributors

> Excerpt — Apache License, Version 2.0 (January 2004)

```
                                 Apache License
                           Version 2.0, January 2004
                        http://www.apache.org/licenses/

   TERMS AND CONDITIONS FOR USE, REPRODUCTION, AND DISTRIBUTION

   1. Definitions.

      "License" shall mean the terms and conditions for use, reproduction,
      and distribution as defined by Sections 1 through 9 of this document.

      "Licensor" shall mean the copyright owner or entity authorized by
      the copyright owner that is granting the License.

   ... [full text at http://www.apache.org/licenses/LICENSE-2.0]

   Licensed under the Apache License, Version 2.0 (the "License");
   you may not use this file except in compliance with the License.
   You may obtain a copy of the License at

       http://www.apache.org/licenses/LICENSE-2.0

   Unless required by applicable law or agreed to in writing, software
   distributed under the License is distributed on an "AS IS" BASIS,
   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
   See the License for the specific language governing permissions and
   limitations under the License.
```

> The complete Apache 2.0 license is available at http://www.apache.org/licenses/LICENSE-2.0.

---

## License of this project

Nalu.Reactor.Navigation itself is licensed under the **MIT License** — see [`LICENSE.md`](LICENSE.md).

The full license texts above are reproduced for convenience. In case of any discrepancy, the
license published by each project's official repository takes precedence.
