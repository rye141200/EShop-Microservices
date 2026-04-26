using System;

namespace Basket.API.Exceptions;

public class CartNotFoundException(string userName)
    : NotFoundException($"Cart with username {userName} is not found!") { }
