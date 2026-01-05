import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RequestsListComponent } from './requests-list';

describe('RequestsList', () => {
  let component: RequestsListComponent;
  let fixture: ComponentFixture<RequestsListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RequestsListComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(RequestsListComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
