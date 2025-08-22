import { Routes } from '@angular/router';
import { HomeComponent } from './home/home.component';
import { PostComponent } from './post/post.component';
import { UserEngagementComponent } from './user-engagement/user-engagement.component';
import { UserFeedComponent } from './user-feed/user-feed.component';

export const routes: Routes = [
    { path: '', component: HomeComponent },
    { path: 'Post', component: PostComponent },
    { path: 'feed', component: UserFeedComponent },
    { path: 'engagement', component: UserEngagementComponent },
    { path: '**', redirectTo: '' } // Wildcard route for 404 page
];
