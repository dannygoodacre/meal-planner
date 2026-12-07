import { useSearchParams } from 'react-router-dom';

/**
 * Reads `?edit=true`, which opens a detail page in edit mode, and returns a callback that removes it once editing ends,
 * so the form's remount after a save (and a reload) opens read-only.
 */
export function useEditParam(): [startEditable: boolean, clear: () => void] {
  const [searchParams, setSearchParams] = useSearchParams();

  const clear = () =>
    setSearchParams(
      current => {
        current.delete('edit');

        return current;
      },
      { replace: true }
    );

  return [searchParams.get('edit') === 'true', clear];
}
