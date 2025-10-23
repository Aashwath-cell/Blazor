using System.Collections.Concurrent;
using EventEase.Models;

namespace EventEase.Services
{
 public class AttendanceService
 {
 private readonly ConcurrentDictionary<string, RegistrationModel> _attendees = new();

 // Event raised when attendees change
 public event Action? AttendeesChanged;

 public IEnumerable<RegistrationModel> GetAttendees() => _attendees.Values;

 public bool Register(RegistrationModel registration)
 {
 if (registration?.Email == null) return false;

 // Ensure registration timestamp is set when registering
 registration.RegisteredAt = DateTime.UtcNow;

 var added = _attendees.TryAdd(registration.Email.ToLowerInvariant(), registration);
 if (added) NotifyChange();
 return added;
 }

 public bool Unregister(string email)
 {
 if (email == null) return false;
 var removed = _attendees.TryRemove(email.ToLowerInvariant(), out _);
 if (removed) NotifyChange();
 return removed;
 }

 public bool IsRegistered(string email)
 {
 if (email == null) return false;
 return _attendees.ContainsKey(email.ToLowerInvariant());
 }

 private void NotifyChange()
 {
 AttendeesChanged?.Invoke();
 }
 }
}
