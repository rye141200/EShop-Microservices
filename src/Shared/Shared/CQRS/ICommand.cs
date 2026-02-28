using System;
using MediatR;

namespace Shared.CQRS;

public interface ICommand : ICommand<Unit> { }

public interface ICommand<out TResponse> : IRequest<TResponse>
    where TResponse : notnull { }
