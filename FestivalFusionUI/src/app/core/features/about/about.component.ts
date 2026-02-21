// src/app/core/features/about/about.component.ts
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-about',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './about.component.html',
  styleUrl: './about.component.css'
})
export class AboutComponent {
  roles = [
    {
      name: 'Reader',
      icon: 'bi-eye',
      color: '#10b981',
      description: 'Browse and explore festivals, artists, venues, and blog content',
      permissions: [
        'View all festivals and events',
        'Browse artist profiles',
        'Explore venues and sponsors',
        'Read blog posts and community stories',
        'Book festival tickets',
        'View own bookings and account'
      ]
    },
    {
      name: 'Writer',
      icon: 'bi-pencil',
      color: '#3b82f6',
      description: 'Create and share content with the Festival Fusion community',
      permissions: [
        'All Reader permissions',
        'Create new blog posts',
        'Write festival stories and reviews',
        'Share community insights',
        'Draft and publish content'
      ]
    },
    {
      name: 'Editor',
      icon: 'bi-pencil-square',
      color: '#f59e0b',
      description: 'Manage and curate content across the platform',
      permissions: [
        'All Writer permissions',
        'Edit existing content',
        'Manage festivals, artists, and venues',
        'Moderate blog posts',
        'Delete inappropriate content',
        'Feature content on homepage'
      ]
    },
    {
      name: 'Moderator',
      icon: 'bi-shield-check',
      color: '#7c3aed',
      description: 'Oversee platform operations and ensure quality standards',
      permissions: [
        'All Editor permissions',
        'View all bookings and reports',
        'Manage user content',
        'Monitor platform activity',
        'Enforce community guidelines',
        'Access administrative features'
      ]
    }
  ];

  features = [
    {
      icon: 'bi-calendar-event',
      title: 'Festival Bookings',
      description: 'Browse upcoming festivals, select your favorite events, choose ticket types (Standard, VIP, Premium, Early Bird), and secure your spot with instant confirmation.',
      link: '/admin/festival'
    },
    {
      icon: 'bi-mic',
      title: 'Artist Profiles',
      description: 'Discover talented performers, explore their genres and styles, view upcoming performances, and connect with the artists who make festivals unforgettable.',
      link: '/admin/artist'
    },
    {
      icon: 'bi-geo-alt',
      title: 'Venue Directory',
      description: 'Explore diverse festival venues, check capacity and amenities, view location details with images, and find the perfect setting for your next event.',
      link: '/admin/venue'
    },
    {
      icon: 'bi-hand-thumbs-up',
      title: 'Sponsor Network',
      description: 'Connect with festival sponsors, discover partnership opportunities, view sponsor contributions, and support the brands that make festivals possible.',
      link: '/admin/sponsor'
    },
    {
      icon: 'bi-journal-text',
      title: 'Community Blog',
      description: 'Read festival stories and reviews, share your experiences, stay updated on festival news, and engage with the vibrant festival community.',
      link: '/admin/blog'
    },
    {
      icon: 'bi-envelope',
      title: 'Contact & Support',
      description: 'Get in touch with our team, submit inquiries and feedback, request assistance, and receive prompt support for all your festival needs.',
      link: '/admin/contact'
    }
  ];
}
