import { Service, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Course } from '../models/course';

@Service()
export class CoursesService {
    private http = inject(HttpClient);
    private baseUrl = 'https://ecertify-web.azurewebsites.net/api';

    getCourses(): Observable<Course[]> {
        return this.http.get<Course[]>(this.baseUrl + '/courses');
    }

}
