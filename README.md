# gRPC Math Service

A simple gRPC client-server application built with C# and .NET 9.0.

## What This Does

- **Server**: Provides remote math operations (Add, Subtract, Multiply, Divide)
- **Client**: Calls the server methods over the network using gRPC

## Technologies Used

- C# / .NET 9.0
- gRPC (Google Remote Procedure Call)
- Protocol Buffers (protobuf)

## How to Run

### Start the Server
```bash
cd MathServer
dotnet run
```

### Run the Client (in a new terminal)
```bash
cd MathClient
dotnet run
```

## What I Learned

- How gRPC works
- Client-server architecture
- Remote Procedure Calls (RPC)
- Protocol Buffers for data serialization
- Error handling in distributed systems

---

Built while learning distributed systems concepts.
