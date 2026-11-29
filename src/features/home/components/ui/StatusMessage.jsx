export function StatusMessage({ className = '', role = 'status', children }) {
  return (
    <p role={role} className={`text-base ${className}`}>
      {children}
    </p>
  );
}
