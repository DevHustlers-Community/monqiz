export function Footer() {
  const year = new Date().getFullYear();

  return (
    <footer className="app-footer">
      <div className="container footer-inner">
        <p>&copy; {year} Monqiz. All rights reserved.</p>
        <p>Blood Donation Platform</p>
      </div>
    </footer>
  );
}
