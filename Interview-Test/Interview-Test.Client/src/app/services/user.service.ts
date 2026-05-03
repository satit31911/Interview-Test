import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class UserService {
  private readonly apiUrl = 'https://localhost:44375/api/User';

  constructor(private http: HttpClient) {}

  getUserById(userId: string): Observable<any> {
    const headers = new HttpHeaders({
      'x-api-key': 'hashedKey'
    });

    return this.http.get<any>(`${this.apiUrl}/getUserById/${userId}`, { headers });
  }

  getAllUsers(): Observable<any> {
    const headers = new HttpHeaders({
      'x-api-key': 'hashedKey'
    });

    return this.http.get<any>(`${this.apiUrl}/getAllUsers`, { headers });
  }
}
