import { render, screen } from "@testing-library/react";
import { useForm } from "react-hook-form";
import { TipoSelect } from "@/components/molecules/TipoSelect";
import { TipoTransacao } from "@/types/domain";

type FormData = {
  tipo: TipoTransacao;
};

function RenderTipoSelect({ disableReceita }: { disableReceita: boolean }) {
  const { register } = useForm<FormData>({
    defaultValues: {
      tipo: TipoTransacao.Despesa,
    },
  });

  return (
    <TipoSelect<FormData>
      name="tipo"
      register={register}
      disableReceita={disableReceita}
    />
  );
}

describe("TipoSelect", () => {
  it("deve desabilitar a opcao receita quando disableReceita for true", () => {
    render(<RenderTipoSelect disableReceita={true} />);

    const opcaoReceita = screen.getByRole("option", { name: "Receita" });
    expect(opcaoReceita).toBeDisabled();
  });

  it("deve manter a opcao receita habilitada quando disableReceita for false", () => {
    render(<RenderTipoSelect disableReceita={false} />);

    const opcaoReceita = screen.getByRole("option", { name: "Receita" });
    expect(opcaoReceita).not.toBeDisabled();
  });
});
