import { TestBed } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { AuthService } from './auth';

describe('AuthService', () => {
  let service: AuthService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.resetTestingModule();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });
    service = TestBed.inject(AuthService);
    httpMock = TestBed.inject(HttpTestingController);
    localStorage.clear();
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should call register endpoint and save session', () => {
    const mockResp = { token: 'jwt-token', name: 'Alice', email: 'alice@test.com', userId: 1 };

    service.register('Alice', 'alice@test.com', 'pass123').subscribe(resp => {
      expect(resp.token).toBe('jwt-token');
      expect(resp.userId).toBe(1);
    });

    const req = httpMock.expectOne('http://localhost:5109/api/auth/register');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ name: 'Alice', email: 'alice@test.com', password: 'pass123' });
    req.flush(mockResp);
  });

  it('should call login endpoint', () => {
    const mockResp = { token: 'jwt-token', name: 'Alice', email: 'alice@test.com', userId: 1 };

    service.login('alice@test.com', 'pass123').subscribe(resp => {
      expect(resp.token).toBe('jwt-token');
    });

    const req = httpMock.expectOne('http://localhost:5109/api/auth/login');
    expect(req.request.method).toBe('POST');
    req.flush(mockResp);
  });

  it('should save and retrieve session from localStorage', () => {
    const resp = { token: 'my-token', name: 'Bob', email: 'bob@test.com', userId: 42 };
    service.saveSession(resp);

    expect(service.token).toBe('my-token');
    expect(service.userName).toBe('Bob');
    expect(service.userId).toBe(42);
    expect(service.isLoggedIn).toBe(true);
  });

  it('should logout and clear session', () => {
    const resp = { token: 'my-token', name: 'Bob', email: 'bob@test.com', userId: 42 };
    service.saveSession(resp);
    service.logout();

    expect(service.token).toBeNull();
    expect(service.isLoggedIn).toBe(false);
  });

  it('should return isLoggedIn false when no token', () => {
    expect(service.isLoggedIn).toBe(false);
  });
});
