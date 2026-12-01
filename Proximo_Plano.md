arquivo para salvar plano caso seja nessesario interromper operação:

> ✅ EXECUTADO por completo em 01/12/2026 (ver `ESTADO.md` — seção
> "Situação"). Mantido aqui como histórico.


Plano — releases + README EN + reorganização MK2
Respostas incorporadas: EN = só README agora · Limpeza = só pexts antigos 0.1.0–0.1.3 · MK2 = código atual (1.0.0) + pexts 0.1.3 e 1.0.0 · Modelo Base não é tocado · snapshots PLANO/REGRAS e bin/obj do MK1 permanecem.
Fase 1 — Releases no GitHub (0.0.2 → 0.1.3)
Criar 5 releases com gh release create (ordem crescente; v0.1.3 vira Latest), tag vX.Y.Z, asset renomeado no padrão já usado (BibliotecaRA_0_0_2.pext, …, BibliotecaRA_0_1_3.pext), notas em PT tiradas do Notas.md/histórico:
- v0.0.2 (pext do Modelo Base): importa só conta + detectados (fim dos 16 mil itens), setting "Usuário do RA", catálogo só como cache
- v0.1.0: atividade/tempo de jogo, ícone oficial do RA, "Importar pastas dos jogos", checkboxes de sync
- v0.1.1: correção do 429 (1 req/s, espera 15/60/180s, cooldown global, sync parcial graciosa)
- v0.1.2: sessões no GameActivity (1 sessão/jogo com tempo do RA)
- v0.1.3: sessões incrementais no GameActivity (delta, sem tempo em dobro)
- 1.0.0 não sobe (aguarda seu teste)
Fase 2 — manifests/installer.yaml → 0.1.3
Substituir o pacote único 0.0.1 por 0.1.3 (Version, PackageUrl .../v0.1.3/BibliotecaRA_0_1_3.pext, RequiredApiVersion 6.17.0, ReleaseDate, Changelog curto) — como manda o PLANO §10 ("novo pacote" = mais recente). (Os acentos do arquivo estão ok; era só o console.)
Fase 3 — README EN primário + pt-BR secundário
- README.md atual → README.pt-BR.md (banner no topo linkando o EN)
- Novo README.md em inglês (padrão de exibição no GitHub): mesmas seções (instalar/usar/desenvolver/limitações), com a estrutura atualizada (MK2 ativo, MK1 congelado, link das releases)
Fase 4 — Duas regras novas no REGRAS
1. §4 Git: gh release é autorizado para versões que já passaram por testes e estão descritas no Notas.md; versão não testada (ex.: 1.0.0) só após o teste do usuário.
2. Nova seção (documentação em inglês): arquivos importantes sempre têm cópia em inglês para globalizar a informação — hoje: README obrigatório em EN (pt-BR vira secundário); demais docs (REGRAS/ESTADO/PLANO/Notas) ganham cópia EN conforme forem mudados.
Fase 5 — Criar Projeto MK2/
- Cópia do Modelo MK 1/playnite-plugin sem bin/obj → Projeto MK2/playnite-plugin
- Cópia do extension.yaml (Version: 1.0.0; bump p/ 1.0.1 só na próxima release)
- Cópia dos .pext 0.1.3 e 1.0.0 para dentro do MK2
- Sem snapshots de PLANO/REGRAS dentro do MK2 (raiz continua sendo a fonte de verdade)
Fase 6 — Apontar ferramentas para o MK2
- CI (build.yml): build → Projeto MK2/playnite-plugin/BibliotecaRA.slnx
- addon.yaml: IconUrl → Projeto%20MK2/playnite-plugin/icon.png
Fase 7 — Limpeza + congelamento do MK1
- Apagar de Modelo MK 1 os pexts 0.1.0, 0.1.1, 0.1.2, 0.1.3 (já subidos nas releases; cópia 0.1.3 fica no MK2); mantém o 1.0.0.pext
- ESTADO.md → Congelamentos: "Modelo MK 1 congelado a partir da 1.0.0 — referência; não alterar sem pedido explícito" (passa a valer junto com o Modelo Base)
Fase 8 — Docs de estrutura + commit
- ESTADO.md: situação nova (releases publicadas, README EN, MK2 criado, MK1 congelado) e próximo passo = testar o .pext 1.0.0
- PLANO.md §6: árvore de pastas com Projeto MK2 (ativo) + MK1 congelado
- Commit + push (automático) e conferir CI verde
Fora do plano (por suas escolhas): não remover snapshots/bin-obj, não mexer no Modelo Base, não traduzir outros docs agora, nada de release da 1.0.0.
Confirma que é isso?