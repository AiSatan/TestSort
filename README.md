# Large File Sorter

[![CI](https://github.com/AiSatan/TestSort/actions/workflows/ci.yml/badge.svg)](https://github.com/AiSatan/TestSort/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/language-C%23-239120?logo=csharp&logoColor=white)
![xUnit](https://img.shields.io/badge/testing-xUnit-blueviolet)
![Tested on Linux](https://img.shields.io/badge/tested_on-Linux-FCC624?logo=linux&logoColor=black)

Two small C# console tools that generate and sort very large text files where every line has the form:

```
<Number>. <String>
```

Sorting is **by the string part first (ordinal), then by the number ascending**:

| Input                                   | Output                                  |
| --------------------------------------- | --------------------------------------- |
| `415. Apple`                            | `1. Apple`                              |
| `30432. Something something something`  | `415. Apple`                           |
| `1. Apple`                              | `2. Banana is yellow`                  |
| `32. Cherry is the best`               | `32. Cherry is the best`               |
| `2. Banana is yellow`                  | `30432. Something something something` |

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

```bash
dotnet build -c Release
```

> Developed and tested on **Linux** (Arch, .NET 10). The tools target any .NET 10 platform, but only Linux has been verified.

---

## Quick start

Generate a 100 MB test file, then sort it:

```bash
# 1. Generate (100 MB, reproducible)
dotnet run -c Release --project src/Generator -- --output data.txt --target 100000000 --seed 42

# 2. Sort -> data.txt.sorted
dotnet run -c Release --project src/Sorter -- --input data.txt
```

> Use `-c Release` for large files — it is significantly faster than the default `Debug` build.

---

## Generator

Creates a file of the required format at an exact target size, with repeated string parts.

```bash
dotnet run -c Release --project src/Generator -- --output <path> [options]
```

| Option           | Alias | Description                                             | Default   |
| ---------------- | ----- | ------------------------------------------------------- | --------- |
| `--output <path>`| `-o`  | Output file path **(required)**                         | —         |
| `--target <n>`   | `-t`  | Target file size in bytes                               | `1024`    |
| `--chunk <n>`    | `-c`  | Size of each independently generated chunk in bytes     | `4194304` |
| `--seed <n>`     | `-s`  | Random seed for reproducible output                     | random    |
| `--force`        | `-f`  | Overwrite the output file if it already exists          | off       |
| `--help`         | `-h`  | Show help                                               | —         |

---

## Sorter

Sorts the file by string part, then number, using a bounded amount of memory.

```bash
dotnet run -c Release --project src/Sorter -- --input <path> [options]
```

| Option           | Alias | Description                                             | Default          |
| ---------------- | ----- | ------------------------------------------------------- | ---------------- |
| `--input <path>` | `-i`  | Input file path **(required)**                          | —                |
| `--output <path>`| `-o`  | Output file path                                        | `<input>.sorted` |
| `--dir <dir>`    | `-d`  | Directory for temporary sorted runs                     | system temp      |
| `--run <n>`      | `-r`  | In-memory run size in bytes (min `1048576`)             | `33554432`       |
| `--force`        | `-f`  | Overwrite the output file if it already exists          | off              |
| `--help`         | `-h`  | Show help                                               | —                |

## Performance

Generating then sorting a 100 GB file on Linux (single NVMe SSD):

```text
>> ./Generator -o test.txt -t 107374182400 -f
Generating..
Processed: 100 GB
Peak memory: 115.2 MB
Elapsed: 0m 51s 469ms
Average throughput: 1.9 GB/s
```

```text
>> ./Sorter -i test.txt -f -d .
Sorting..
Processed: 100 GB
Peak memory: 2.5 GB
Elapsed: 15m 8s 57ms
Average throughput: 112.8 MB/s
```

---

## Tests

```bash
dotnet test
```

Run a single category:

```bash
dotnet test --filter Category=Unit          
dotnet test --filter Category=Integration   
dotnet test --filter Category=E2E           
```

---

## Project structure

```
src/
├── Generator/        Test-file generator (console app)
│   ├── Core/         FileGenerator, Vocabulary, Chunk/ (ChunkGenerator, ChunkPlan)
│   └── Internal/     CLI options
├── Sorter/           External merge sorter (console app)
│   ├── Core/         ExternalSorter, Format/ (parsing + comparison), Runners/ (split + merge)
│   └── Internal/     CLI options
└── Shared/           CLI parsing, file helpers, result reporting

tests/
└── Tests/            xUnit — Unit / Integration / E2E
```
