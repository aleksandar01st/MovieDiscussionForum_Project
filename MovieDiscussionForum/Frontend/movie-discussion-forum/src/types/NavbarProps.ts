export interface NavbarProps {
  user: { Name: string; ProfilePictureUrl?: string; IsAuthor: boolean } | null;
  setUser: (
    user: { Name: string; ProfilePictureUrl?: string; IsAuthor: boolean } | null
  ) => void;
}
