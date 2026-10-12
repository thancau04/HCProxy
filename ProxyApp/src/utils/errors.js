/**
 * Custom Typed Errors for HCProxy Frontend Resilience
 */

export class AppError extends Error {
  constructor(message, details = null) {
    super(message);
    this.name = this.constructor.name;
    this.details = details;
    if (Error.captureStackTrace) {
      Error.captureStackTrace(this, this.constructor);
    }
  }
}

export class NetworkError extends AppError {
  constructor(message = 'Network connection failed or unreachable', details = null) {
    super(message, details);
    this.name = 'NetworkError';
    this.isNetworkError = true;
  }
}

export class TimeoutError extends AppError {
  constructor(message = 'Request timed out after waiting for server response', details = null) {
    super(message, details);
    this.name = 'TimeoutError';
    this.isTimeout = true;
  }
}

export class AuthError extends AppError {
  constructor(message = 'Authentication failed or session expired', status = 401, details = null) {
    super(message, details);
    this.name = 'AuthError';
    this.status = status;
    this.isAuthError = true;
  }
}

export class ServerError extends AppError {
  constructor(message = 'Internal server error occurred', status = 500, details = null) {
    super(message, details);
    this.name = 'ServerError';
    this.status = status;
    this.isServerError = true;
  }
}
