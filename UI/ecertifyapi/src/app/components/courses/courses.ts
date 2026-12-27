import { Component, inject, OnInit } from '@angular/core';
import { Course } from '../../models/course';
import { CoursesService } from '../../services/courses.service';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { TechFilter } from '../tech-filter/tech-filter';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [CommonModule, TechFilter, FormsModule],
  selector: 'app-courses',
  styleUrl: './courses.css',
  templateUrl: './courses.html',
})
export class Courses implements OnInit {

  courses: Course[] = [];
  onlyAvailableTest = false;
  technologySelected: string = 'Azure'; // Default selected technology
  techData = [
    { name: 'Angular New', image: '../../../assets/technologies/angular.svg' },
    { name: 'React', image: '../../../assets/technologies/react.svg' },
    { name: 'Azure', image: '../../../assets/technologies/azure.svg' },
    {
      name: '.Net Core',
      image: '../../../assets/technologies/dotnet-core.svg',
    },
    {
      name: 'Javascript',
      image: '../../../assets/technologies/javascript.svg',
    },
    { name: 'Java', image: '../../../assets/technologies/java.svg' },
    { name: 'SQL', image: '../../../assets/technologies/sql.svg' },
    {
      name: 'React Native',
      image: '../../../assets/technologies/react-native.svg',
    },
    { name: 'AWS', image: '../../../assets/technologies/aws.svg' },
    { name: 'Docker', image: '../../../assets/technologies/docker.svg' },
  ]; // List of technologies with names and images
  filteredCourses: Course[] = [];

  private courseService = inject(CoursesService);
  private router = inject(Router);

  ngOnInit(): void {
    this.loadCourses();
  }

  onTechSelected(tech: string): void {
    console.log(`${tech} selected`);
    this.technologySelected = tech;
    this.applyFilters();
  }

  loadCourses(): void {
    this.courseService.getCourses().subscribe(courses => {
      this.courses = courses;
      this.applyFilters(); // Initialize filtered courses
    });
  }

  applyFilters(): void {
    // Base filter: Filter courses by selected technology
    let filtered = this.courses.filter((course) =>
      course.title
        .toLocaleLowerCase()
        .startsWith(this.technologySelected.toLocaleLowerCase())
    );
    if (this.onlyAvailableTest) {
      filtered = filtered.filter((course) => course.questionsAvailable);
    }

    this.filteredCourses = filtered;
  }

  getCoursesForTech(tech: string): Course[] {
    return this.courses.filter((course) =>
      course.title.toLocaleLowerCase().startsWith(tech.toLocaleLowerCase())
    );
  }

  startTest(courseId: string): void {
    console.log(`Start test for course ID: ${courseId}`);

    // Store data in session storage or local storage
    // sessionStorage.setItem('userId', this.userId.toString());
    sessionStorage.setItem('courseId', courseId);

    // Navigate to the start-a-test route
    this.router.navigate(['/exam/start']);
  }
}