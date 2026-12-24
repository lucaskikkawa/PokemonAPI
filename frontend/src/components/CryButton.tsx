import { useEffect, useRef, useState } from "react";
import type { PokemonCries } from "../api/types";
import "./CryButton.css";

interface CryButtonProps {
  cries: PokemonCries;
  pokemonName: string;
}

type CryState = "idle" | "playing" | "failed";

/**
 * Toca o grito atual e, se o navegador não conseguir, tenta o grito dos jogos antigos.
 * Os arquivos da PokéAPI são .ogg, que alguns navegadores (Safari antigo) não tocam.
 */
export function CryButton({ cries, pokemonName }: CryButtonProps) {
  const [state, setState] = useState<CryState>("idle");
  const audioRef = useRef<HTMLAudioElement | null>(null);
  const sources = [cries.latest, cries.legacy].filter((url): url is string => Boolean(url));

  useEffect(() => {
    return () => {
      audioRef.current?.pause();
    };
  }, []);

  async function play() {
    audioRef.current?.pause();

    for (const source of sources) {
      const audio = new Audio(source);
      audioRef.current = audio;
      audio.onended = () => setState("idle");
      try {
        await audio.play();
        setState("playing");
        return;
      } catch {
        // tenta a próxima fonte
      }
    }

    setState("failed");
  }

  if (sources.length === 0) {
    return (
      <button type="button" className="cry-button" disabled>
        Sem grito disponível
      </button>
    );
  }

  return (
    <div className="cry">
      <button
        type="button"
        className={state === "playing" ? "cry-button is-playing" : "cry-button"}
        onClick={play}
        aria-label={`Tocar o grito de ${pokemonName}`}
      >
        <span className="cry-icon" aria-hidden="true">
          {state === "playing" ? "🔊" : "🔈"}
        </span>
        {state === "playing" ? "Tocando..." : "Ouvir o grito"}
      </button>
      {state === "failed" && (
        <p className="cry-error" role="alert">
          Seu navegador não conseguiu tocar o áudio.
        </p>
      )}
    </div>
  );
}
