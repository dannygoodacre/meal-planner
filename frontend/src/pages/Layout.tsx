import { ChevronLeft } from 'lucide-react';
import { Link, Outlet, useLocation } from 'react-router-dom';

import ThemeToggle from '@/components/ThemeToggle';
import { Button } from '@/components/ui/button';

export default function Layout() {
  const { pathname } = useLocation();

  return (
    <div className='bg-neutral-50 dark:bg-[oklch(0.175_0_0)] min-h-screen w-full p-6 flex flex-col'>
      {pathname !== '/' && (
        <header className='mb-6'>
          <Button asChild variant='outline' className='h-10 px-3 text-lg font-bold text-primary'>
            <Link to='/'>
              <ChevronLeft className='size-6' />
              Home
            </Link>
          </Button>
        </header>
      )}

      <Outlet />

      {/* Equal columns keep the gap between toggle and version on the centre line. */}
      <footer className='mt-auto pt-8 grid grid-cols-2 items-center gap-3 text-xs text-muted-foreground'>
        <div className='justify-self-end'>
          <ThemeToggle />
        </div>
        <span>v{import.meta.env.VITE_APP_VERSION ?? '0.0.0-dev'}</span>
      </footer>
    </div>
  );
}
