{
  inputs.nixpkgs.url = "github:NixOS/nixpkgs/nixos-unstable";
  outputs = { self, nixpkgs }: 
    let
      system = "x86_64-linux"; # Adjust to your system, e.g., "aarch64-darwin"
      pkgs = nixpkgs.legacyPackages.${system};
    in {
      devShells.${system}.default = pkgs.mkShell {
        buildInputs = [
          pkgs.dotnet-sdk
          pkgs.faudio
          pkgs.omnisharp-roslyn
          pkgs.nodejs_22
        ]; # Add your unstable packages here
      };
    };
}

