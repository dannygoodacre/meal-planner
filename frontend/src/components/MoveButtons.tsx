import { ChevronDown, ChevronUp } from 'lucide-react';

import { Button } from '@/components/ui/button';

import type { MouseEventHandler } from 'react';

export interface MoveButtonsProps {
  canMoveUp: boolean;
  canMoveDown: boolean;
  onMoveUp: MouseEventHandler<HTMLButtonElement>;
  onMoveDown: MouseEventHandler<HTMLButtonElement>;
}

interface Props extends MoveButtonsProps {
  // Names the item in the accessible labels, e.g. "Move Oats up".
  label: string;
}

const className = 'h-7 w-7 text-muted-foreground hover:text-foreground cursor-pointer';

export default function MoveButtons({ label, canMoveUp, canMoveDown, onMoveUp, onMoveDown }: Props) {
  return (
    <div className='flex items-center'>
      <Button
        type='button'
        variant='ghost'
        size='icon'
        className={className}
        disabled={!canMoveUp}
        onClick={onMoveUp}
        title={`Move ${label} up`}
        aria-label={`Move ${label} up`}
      >
        <ChevronUp className='h-4 w-4' />
      </Button>
      <Button
        type='button'
        variant='ghost'
        size='icon'
        className={className}
        disabled={!canMoveDown}
        onClick={onMoveDown}
        title={`Move ${label} down`}
        aria-label={`Move ${label} down`}
      >
        <ChevronDown className='h-4 w-4' />
      </Button>
    </div>
  );
}
