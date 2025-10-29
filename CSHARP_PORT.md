# C# Port Documentation

This document describes the C# port of Proteus located in the `csharp/` directory.

## Summary

The Rust implementation of Proteus (~9,600 lines) has been ported to C#. The port includes:

### Fully Implemented Modules

1. **Crypto Module** (All files complete)
   - ChaCha20-Poly1305 encryption/decryption with Salsa20 nonce generation
   - SHA256-based key derivation
   - X25519 public key operations with DER/PEM encoding

2. **Lang/Types Module** (All files complete)
   - Complete type system with numeric types, arrays, and formats
   - Field semantics and PSF structures
   - Cryptographic specifications and options

3. **Lang/IR Module** (All files complete)
   - Task provider interfaces and task graph structures
   - Complete instruction set (16 instruction types)

4. **Lang/Data and Lang/Message** (Complete)
   - Runtime data type definitions
   - Message structure with field manipulation

### Skeleton Implementations

The following modules have structure defined but need implementation details:

1. **Lang/Compiler**
   - Parser (needs PSF grammar implementation)
   - Compiler (needs task graph compilation logic)

2. **Lang/Interpreter**
   - VirtualMachine (needs instruction execution logic)
   - Interpreter (needs bidirectional forwarding)
   - Loader (needs task synchronization)

3. **Net Module**
   - Basic TCP connection structure defined
   - Needs buffered reading, frame parsing, SOCKS, and PT protocol support

4. **Cli Module**
   - Command structure complete
   - Mode implementations needed (socks, pt, check)

## File Mapping: Rust → C#

| Rust File | C# File | Status |
|-----------|---------|--------|
| src/crypto/kdf.rs | Crypto/Kdf.cs | ✅ Complete |
| src/crypto/chacha.rs | Crypto/Chacha.cs | ✅ Complete |
| src/crypto/pubkey.rs | Crypto/X25519PubKey.cs | ✅ Complete |
| src/lang/types.rs | Lang/Types/*.cs (split into 6 files) | ✅ Complete |
| src/lang/data.rs | Lang/Data.cs | ✅ Complete |
| src/lang/message.rs | Lang/Message.cs | ✅ Complete |
| src/lang/ir/bridge.rs | Lang/IR/Bridge.cs | ✅ Complete |
| src/lang/ir/v1.rs | Lang/IR/InstructionV1.cs | ✅ Complete |
| src/lang/compiler/parser.rs | Lang/Compiler/Parser.cs | 🚧 Skeleton |
| src/lang/compiler/mod.rs | Lang/Compiler/Compiler.cs | 🚧 Skeleton |
| src/lang/interpreter/vm.rs | Lang/Interpreter/VirtualMachine.cs | 🚧 Skeleton |
| src/lang/interpreter/mod.rs | Lang/Interpreter/Interpreter.cs | 🚧 Skeleton |
| src/lang/interpreter/loader.rs | Lang/Interpreter/Interpreter.cs | 🚧 Skeleton |
| src/net/mod.rs | Net/NetworkConnection.cs | 🚧 Skeleton |
| src/cli/args.rs | Cli/Args.cs | 🚧 Skeleton |
| src/main.rs | Program.cs | ✅ Complete |

## Design Decisions

### 1. Module Organization

The C# port splits the large Rust `types.rs` file (1012 lines) into multiple focused files:
- `Role.cs` - Role enum and extensions
- `Identifier.cs` - Identifier type
- `PrimitiveTypes.cs` - Numeric and primitive types
- `Arrays.cs` - Array types
- `Formats.cs` - Format definitions
- `Semantics.cs` - Field semantics
- `CryptoSpec.cs` - Crypto specifications

This follows C# conventions where each major type gets its own file.

### 2. Pattern Matching

Rust's exhaustive `match` expressions are translated to C# switch expressions and pattern matching:

```rust
// Rust
match value {
    Data::Bytes(b) => ...,
    Data::Format(f) => ...,
    _ => ...
}
```

```csharp
// C#
value switch
{
    Data.BytesData b => ...,
    Data.FormatData f => ...,
    _ => ...
}
```

### 3. Error Handling

Rust's `Result<T, E>` is replaced with exceptions in C#, while `Option<T>` maps to nullable types:

```rust
// Rust
pub fn foo() -> Result<Bar, Error>
pub fn baz() -> Option<Qux>
```

```csharp
// C#
public Bar Foo() // throws exception on error
public Qux? Baz() // returns null if none
```

### 4. Async/Await

Both languages use async/await, but with different runtimes:

```rust
// Rust (Tokio)
#[tokio::main]
async fn main() -> anyhow::Result<()> {
    cli::run().await
}
```

```csharp
// C# (Task-based)
static async Task<int> Main(string[] args)
{
    return await rootCommand.InvokeAsync(args);
}
```

### 5. Traits vs Interfaces

Rust traits are implemented as C# interfaces:

```rust
// Rust
pub trait TaskProvider {
    fn get_init_task(&self) -> Task;
}
```

```csharp
// C#
public interface ITaskProvider
{
    Task GetInitTask();
}
```

### 6. Procedural Macros

Rust's `enum_from` macro is replaced with manual implementations in C#:

```rust
// Rust
#[enum_from::enum_from]
pub enum Data {
    Bytes(Bytes),
    Number(u128),
}
// Auto-generates From<Bytes> for Data, etc.
```

```csharp
// C#
public abstract class Data
{
    public sealed class BytesData : Data { ... }
    public sealed class NumberData : Data { ... }

    public static Data From(byte[] bytes) => new BytesData(bytes);
    public static Data From(UInt128 number) => new NumberData(number);
}
```

## Dependencies

| Rust Crate | C# Package | Purpose |
|------------|------------|---------|
| chacha20poly1305 | BouncyCastle.Cryptography | ChaCha20-Poly1305 encryption |
| salsa20 | BouncyCastle.Cryptography | Salsa20 stream cipher |
| x25519-dalek | BouncyCastle.Cryptography | X25519 key exchange |
| sha256 | System.Security.Cryptography | SHA256 hashing |
| clap | System.CommandLine | CLI parsing |
| tokio | System.Threading.Tasks | Async runtime |
| env_logger | Microsoft.Extensions.Logging | Logging |
| petgraph | QuikGraph | Graph data structures |
| pest | (ANTLR4 recommended) | Parser generator |
| anyhow | Exceptions | Error handling |
| bytes | byte[] / Memory&lt;byte&gt; | Byte buffers |

## Building and Running

### Prerequisites

- .NET 8.0 SDK or later
- Linux, macOS, or Windows

### Build

```bash
cd /home/user/proteus
dotnet build csharp/Proteus/Proteus.csproj
```

### Run

```bash
# Display help
dotnet run --project csharp/Proteus/Proteus.csproj -- --help

# Check a protocol (when implemented)
dotnet run --project csharp/Proteus/Proteus.csproj -- check tests/fixtures/basic.psf
```

## Implementation Roadmap

To complete the C# port, implement in this order:

### Phase 1: Parser (High Priority)
- [ ] Choose parser approach (ANTLR4 recommended)
- [ ] Implement PSF grammar
- [ ] Parse FORMAT blocks
- [ ] Parse SEMANTICS blocks
- [ ] Parse SEQUENCE specifications
- [ ] Parse CRYPTO specifications
- [ ] Parse OPTIONS
- [ ] Unit tests for parser

### Phase 2: Compiler
- [ ] Implement task graph construction
- [ ] Generate instructions for messages
- [ ] Handle encryption directives
- [ ] Implement TaskGraphImpl
- [ ] Unit tests for compiler

### Phase 3: Interpreter
- [ ] Implement all 16 VM instructions
- [ ] Complete IOStream implementation
- [ ] Complete CryptoStream implementation
- [ ] Implement bidirectional forwarding
- [ ] Add task synchronization
- [ ] Unit tests for interpreter

### Phase 4: Networking
- [ ] Buffered reading with frame parsing
- [ ] SOCKS protocol support
- [ ] Pluggable transport v1 support
- [ ] TCP connection management
- [ ] Unit tests for networking

### Phase 5: CLI Modes
- [ ] Implement check mode
- [ ] Implement SOCKS mode
- [ ] Implement PT mode
- [ ] Integration tests

### Phase 6: Testing & Documentation
- [ ] Comprehensive unit tests
- [ ] Integration tests
- [ ] System tests (if feasible)
- [ ] Performance benchmarks
- [ ] API documentation
- [ ] Usage examples

## Testing Strategy

### Unit Tests
Each module should have corresponding unit tests:
- `Proteus.Tests.Crypto` - Test encryption/decryption
- `Proteus.Tests.Lang.Types` - Test type system
- `Proteus.Tests.Lang.IR` - Test instruction definitions
- `Proteus.Tests.Lang.Compiler` - Test compilation
- `Proteus.Tests.Lang.Interpreter` - Test VM execution

### Integration Tests
Test complete protocols:
- Basic protocol (no encryption)
- Encrypted protocol
- Protocol with dynamic fields
- Protocol with padding

### System Tests
If feasible, test with actual network traffic:
- SOCKS proxy functionality
- Pluggable transport compatibility
- Performance under load

## Performance Considerations

The C# implementation should achieve similar performance to Rust:

1. **Use `Span<T>` and `Memory<T>`** for efficient byte manipulation
2. **Use `ArrayPool<byte>`** for buffer pooling
3. **Minimize allocations** in hot paths
4. **Profile** with BenchmarkDotNet
5. **Consider `unsafe` code** for critical sections if needed

## Known Limitations

1. **Parser not implemented**: PSF file parsing needs completion
2. **Compiler not implemented**: Task graph generation needs completion
3. **Interpreter partial**: VM instruction execution needs completion
4. **No tests yet**: Test project needs creation
5. **Documentation incomplete**: XML docs needed for public APIs

## Contribution Guidelines

When completing the skeleton implementations:

1. **Maintain functional parity** with Rust version
2. **Follow C# conventions**: PascalCase, async suffix, etc.
3. **Add XML documentation** for public APIs
4. **Include unit tests** for new functionality
5. **Update this document** with your progress

## References

- Original Rust repository: https://github.com/unblockable/proteus
- Proteus research paper: https://www.petsymposium.org/foci/2023/foci-2023-0013.pdf
- .NET documentation: https://learn.microsoft.com/dotnet/
- QuikGraph: https://github.com/KeRNeLith/QuikGraph
- System.CommandLine: https://learn.microsoft.com/dotnet/standard/commandline/
