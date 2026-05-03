import {Component, OnInit} from '@angular/core';
import {CommonModule} from '@angular/common';
import { UserService } from 'src/app/services/user.service';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
    standalone: true,
    selector: 'app-user-detail',
    imports: [CommonModule],
    templateUrl: './user-detail.component.html',
    styleUrls: ['./user-detail.component.scss']
})
export class UserDetailComponent implements OnInit {
    user: any;

    constructor(private route: ActivatedRoute, private router: Router, private userService: UserService) {}

    ngOnInit(): void {
        const userId = this.route.snapshot.paramMap.get('id');
        if (userId) {
            this.loadUserDetail(userId);
        }
    }

    loadUserDetail(userId: string) {
        this.userService.getUserById(userId).subscribe({
        next: (data) => {
            this.user = data;
        },
        error: (err) => console.error('Error fetching user detail', err)
        });
    }

    goBack() {
        this.router.navigate(['/users']);
    }
}
