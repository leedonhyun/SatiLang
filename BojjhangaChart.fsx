//#r "nuget: OxyPlot.Wpf"
//#r "nuget: System.Text.Json"

//open System
//open System.IO
//open System.Text.Json
//open System.Windows
//open OxyPlot
//open OxyPlot.Series
//open OxyPlot.Wpf

//type SatiContext = {
//    Focus: int
//    Calmness: int
//    HindranceLevel: int
//    Mindfulness: int
//    InsightLevel: int
//    BojjhangaLevels: Map<string, int>
//}

//type PracticeLog = {
//    Timestamp: string
//    Practice: string
//    Before: SatiContext
//    After: SatiContext
//}

//let logs =
//    let json = File.ReadAllText("sati_simulation.json")
//    JsonSerializer.Deserialize<PracticeLog list>(json)

//let factors =
//    [ "sati"; "dhamma_vicaya"; "viriya";
//      "piti"; "passaddhi"; "samadhi"; "upekkha" ]

//let model = PlotModel(Title = "Bojjhanga Levels Over Time")

//for factor in factors do
//    let series = LineSeries(Title = factor)
//    logs |> List.iteri (fun i log ->
//        let level = log.After.BojjhangaLevels.[factor]
//        series.Points.Add(DataPoint(float i, float level))
//    )
//    model.Series.Add(series)

//let window = Window(Width = 1000.0, Height = 600.0, Title = "Bojjhanga Chart")
//let plotView = PlotView(Model = model)
//window.Content <- plotView

//[<STAThread>]
//do
//    let app = Application()
//    app.Run(window) |> ignore
#r "nuget: Plotly.NET"
#r "nuget: System.Text.Json"

open Plotly.NET
open Plotly.NET.LayoutObjects
open System.IO
open System.Text.Json
typeof<Chart>.Assembly.FullName
// -----------------------------
// JSON 타입 정의
// -----------------------------
type SatiContext = {
    Focus: int
    Calmness: int
    HindranceLevel: int
    Mindfulness: int
    InsightLevel: int
    BojjhangaLevels: Map<string, int>
}

type PracticeLog = {
    Timestamp: string
    Practice: string
    Before: SatiContext
    After: SatiContext
}

// -----------------------------
// JSON 로드
// -----------------------------
let logs =
    let json = File.ReadAllText("sati_simulation.json")
    JsonSerializer.Deserialize<PracticeLog list>(json)

// -----------------------------
// 칠각지 요소
// -----------------------------
let factors =
    [ "sati"; "dhamma_vicaya"; "viriya";
      "piti"; "passaddhi"; "samadhi"; "upekkha" ]

// -----------------------------
// 포인트 생성 함수
// -----------------------------
let mkPoints factor =
    logs
    |> List.mapi (fun i log ->
        let y = float log.After.BojjhangaLevels.[factor]
        (float i, y)
    )

// -----------------------------
// Layout 생성
// -----------------------------
let layout =
    Layout.init(Title = Title.init("Bojjhanga Levels Over Time"))

// -----------------------------
// 그래프 표시
// -----------------------------
let traces =
    factors
    |> List.map (fun factor ->
        let pts = mkPoints factor

        Chart.Line(
            pts,
            Name = factor
        )
    )
let yAxis =
    LinearAxis.init(
        TickVals = [0;1;2;3;4;5;6;7],
        TickText = [
            "0 없음"
            "1 매우낮음"
            "2 낮음"
            "3 보통"
            "4 양호"
            "5 높음"
            "6 매우높음"
            "7 충만"
        ]
    )
let chart =
    Chart.combine traces
    |> Chart.withTitle "Bojjhanga Levels Over Time"
    //|> Chart.withYAxisStyle(
    //    TitleText = "Level",
    //    MinMax = (0.0, 7.0)
    //)
chart |> Chart.show
