# Proteus C# Port

This directory contains a C# port of the Proteus project, originally written in Rust.

## Overview

Proteus is a tool for establishing network communication tunnels to a proxy server using network protocols that can be programmed by users. This C# implementation aims to maintain functional parity with the original Rust version while leveraging C#/.NET idioms and libraries.

## Project Structure

```
csharp/Proteus/
├── Crypto/                  # Cryptographic primitives (COMPLETE)
│   ├── Chacha.cs           # ChaCha20-Poly1305 encryption/decryption
│   ├── Kdf.cs              # Key derivation functions
│   ├── CipherKind.cs       # Cipher type enumeration
│   └── X25519PubKey.cs     # X25519 public key operations
├── Lang/
│   ├── Types/              # Type system (COMPLETE)
│   │   ├── Role.cs         # Client/Server role enum
│   │   ├── Identifier.cs   # Identifier type
│   │   ├── PrimitiveTypes.cs # Numeric and primitive types
│   │   ├── Arrays.cs       # Array types (primitive and dynamic)
│   │   ├── Formats.cs      # Format definitions
│   │   ├── Semantics.cs    # Field semantics and PSF components
│   │   └── CryptoSpec.cs   # Cryptographic specifications
│   ├── IR/                 # Intermediate Representation (COMPLETE)
│   │   ├── Bridge.cs       # Task provider interfaces
│   │   └── InstructionV1.cs # Instruction set definitions
│   ├── Compiler/           # PSF Compiler (SKELETON)
│   │   ├── Parser.cs       # PSF file parser
│   │   └── Compiler.cs     # Compiler and task graph generator
│   ├── Interpreter/        # VM and Interpreter (SKELETON)
│   │   ├── VirtualMachine.cs # Instruction execution VM
│   │   ├── Interpreter.cs  # Main interpreter orchestrator
│   │   └── Loader.cs       # Task loader and executor
│   ├── Data.cs            # Runtime data types (COMPLETE)
│   └── Message.cs         # Message structure and operations (COMPLETE)
├── Net/                    # Networking (SKELETON)
│   └── NetworkConnection.cs # TCP connection abstractions
├── Cli/                    # CLI interface (SKELETON)
│   └── Args.cs            # Command-line argument parsing
├── Program.cs             # Main entry point (COMPLETE)
└── Proteus.csproj         # Project file (COMPLETE)
```

## Implementation Status

### ✅ Complete Modules

- **Crypto**: Full implementation of ChaCha20-Poly1305, KDF, and X25519 public key operations
- **Lang/Types**: Complete type system including primitives, arrays, formats, semantics, and PSF structures
- **Lang/IR**: Complete instruction set and task graph interfaces
- **Lang/Data**: Runtime data type definitions
- **Lang/Message**: Message structure with field manipulation

### 🚧 Skeleton/Partial Modules

- **Lang/Compiler**: Structure defined, needs implementation
  - Parser: Needs PSF grammar implementation (consider ANTLR4)
  - Compiler: Needs task graph compilation and instruction generation

- **Lang/Interpreter**: Structure defined, needs implementation
  - VirtualMachine: Instruction execution logic needed
  - Interpreter: Bidirectional forwarding orchestration needed
  - Loader: Task synchronization logic needed

- **Net**: Basic structure, needs full networking implementation
  - Buffered reading and frame parsing
  - SOCKS protocol support
  - Pluggable transport protocol support

- **Cli**: Command structure defined, needs mode implementations
  - SOCKS mode
  - PT (Pluggable Transport) mode
  - Check mode (protocol validation)

## Dependencies

The project uses the following NuGet packages:

- **BouncyCastle.Cryptography** (2.3.1): Cryptographic operations
- **System.CommandLine** (2.0.0-beta4): CLI argument parsing
- **Microsoft.Extensions.Logging** (8.0.0): Logging infrastructure
- **Microsoft.Extensions.Logging.Console** (8.0.0): Console logging
- **QuikGraph** (2.5.0): Graph data structures for task graphs

## Building

```bash
dotnet build csharp/Proteus/Proteus.csproj
```

## Running

```bash
# Check a protocol specification file
dotnet run --project csharp/Proteus/Proteus.csproj -- check <protocol-file> --num-bytes 1024

# Run in SOCKS mode (not yet implemented)
dotnet run --project csharp/Proteus/Proteus.csproj -- socks

# Run in PT mode (not yet implemented)
dotnet run --project csharp/Proteus/Proteus.csproj -- pt
```

## Implementation Notes

### Rust to C# Translation

Key differences between the Rust and C# implementations:

1. **Async/Await**: Both use async/await, but Rust's Tokio runtime is replaced with C#'s Task-based async model

2. **Memory Management**:
   - Rust: Ownership and borrowing
   - C#: Garbage collection and reference types

3. **Pattern Matching**:
   - Rust: Exhaustive `match` expressions
   - C#: Switch expressions and pattern matching

4. **Error Handling**:
   - Rust: `Result<T, E>` and `Option<T>`
   - C#: Exceptions and nullable types

5. **Traits vs Interfaces**:
   - Rust: Traits with default implementations
   - C#: Interfaces (default implementations in C# 8.0+)

6. **Procedural Macros**:
   - Rust: `enum_from` macro for automatic implementations
   - C#: Manual implementations or source generators

### Parser Implementation

The Rust version uses Pest parser generator with a grammar file (`proteus_lite.pest`). For C#, consider:

- **ANTLR4**: Generate parser from grammar (most similar to Pest)
- **Sprache**: Parser combinator library
- **Manual**: Recursive descent parser

The PSF grammar includes:
- FORMAT blocks with field definitions
- SEMANTICS blocks with field bindings
- SEQUENCE specifications
- CRYPTO specifications
- OPTIONS settings

### Task Graph

The task graph uses QuikGraph (similar to Rust's petgraph) to represent protocol message dependencies and execution order.

### Virtual Machine

The VM executes 16 instruction types:
1. ReadNet/ReadApp - Read from network/application
2. WriteNet/WriteApp - Write to network/application
3. ConcretizeFormat - Instantiate format with concrete sizes
4. CreateMessage - Allocate message from format
5. GetArrayBytes/GetNumericValue - Extract field values
6. SetArrayBytes/SetNumericValue - Set field values
7. EncryptField/DecryptField - Cryptographic operations
8. ComputeLength - Calculate dynamic lengths
9. InitFixedSharedKey - Initialize encryption
10. WriteNetTwice - Split network writes
11. SaveKey - Store public keys

## Testing

```bash
dotnet test csharp/Proteus.Tests/Proteus.Tests.csproj
```

(Test project not yet created)

## Next Steps

To complete this port:

1. **Implement Parser**:
   - Add ANTLR4 grammar for PSF files
   - Or implement recursive descent parser
   - Parse all PSF components (formats, semantics, sequence, crypto, options)

2. **Implement Compiler**:
   - Task graph construction using QuikGraph
   - Instruction generation for each message
   - Handle encryption/decryption directives
   - Optimize instruction sequences

3. **Implement Interpreter**:
   - Complete VM instruction execution for all 16 types
   - Implement bidirectional forwarding
   - Add task synchronization between directions
   - Share crypto state properly

4. **Implement Networking**:
   - Complete buffered readers with frame parsing
   - Add SOCKS protocol support
   - Add pluggable transport v1 protocol support

5. **Add Tests**:
   - Unit tests for all modules
   - Integration tests with mock protocols
   - System tests (if possible)

6. **Documentation**:
   - XML documentation comments
   - Usage examples
   - Protocol specification guide

## Original Rust Project

This port is based on the Rust implementation:
- Repository: https://github.com/unblockable/proteus
- Original size: ~9,600 lines of Rust code
- Version ported: v0.2.0

## License

This C# port maintains the same license as the original Rust project.

## Citation

If you use Proteus in your research, please cite:

```
@inproceedings{proteus-foci2023,
  title = {Proteus: Programmable Protocols for Censorship Circumvention},
  author = {Wails, Ryan and Jansen, Rob and Johnson, Aaron and Sherr, Micah},
  booktitle = {Workshop on Free and Open Communication on the Internet},
  year = {2023},
}
```

## Contributing

When contributing to this C# port, please:

1. Maintain functional parity with the Rust version
2. Follow C# coding conventions
3. Add XML documentation comments
4. Include unit tests
5. Update this README with your changes

## Contact

For questions about this C# port or the original Rust project, please see the main project repository.
