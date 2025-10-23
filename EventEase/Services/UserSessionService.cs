using EventEase.Models;

namespace EventEase.Services
{
 public class UserSessionService
 {
 private RegistrationModel? _currentUser;

 public RegistrationModel? CurrentUser => _currentUser;

 public bool IsLoggedIn => _currentUser != null;

 public void StartSession(RegistrationModel user)
 {
 _currentUser = user;
 }

 public void EndSession()
 {
 _currentUser = null;
 }
 }
}
