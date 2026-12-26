import SwiftUI

/// A mail provider's mark in the add-mailbox lists of the Mac, iPhone and iPad apps: Google's "G",
/// Microsoft's four squares, iCloud's cloud, and short names in the provider's colour. All are drawn
/// in the same box, so names beside them line up.
public struct ProviderMark: View {
    private let pick: AccountsProviderPick

    public init(_ pick: AccountsProviderPick) { self.pick = pick }

    public var body: some View {
        Group {
            switch pick {
            case .google: GoogleG().frame(width: 22, height: 22)
            case .microsoft: squares
            case .icloud:
                Image(systemName: "icloud.fill").font(.system(size: 19))
                    .foregroundStyle(LinearGradient(colors: [Color(red: 0.35, green: 0.75, blue: 1), Color(red: 0.1, green: 0.48, blue: 0.95)], startPoint: .top, endPoint: .bottom))
            case .webde: word("WEB", Color(red: 1, green: 0.85, blue: 0), .black)
            case .gmx: word("GMX", Color(red: 0.11, green: 0.27, blue: 0.61), .white)
            case .yahoo: word("Y!", Color(red: 0.38, green: 0, blue: 0.82), .white)
            case .fastmail: word("F", Color(red: 0, green: 0.4, blue: 0.73), .white)
            default: Image(systemName: "envelope.fill").font(.system(size: 17)).foregroundStyle(.secondary)
            }
        }
        .frame(width: 30, height: 24)
        .accessibilityHidden(true)
    }

    private func word(_ text: String, _ background: Color, _ foreground: Color) -> some View {
        Text(verbatim: text)
            .font(.system(size: text.count > 2 ? 10 : 14, weight: .bold))
            .foregroundStyle(foreground)
            .frame(width: 30, height: 22)
            .background(background, in: RoundedRectangle(cornerRadius: 5))
    }

    private var squares: some View {
        VStack(spacing: 1.5) {
            HStack(spacing: 1.5) {
                Color(red: 0.95, green: 0.31, blue: 0.13)
                Color(red: 0.5, green: 0.73, blue: 0)
            }
            HStack(spacing: 1.5) {
                Color(red: 0, green: 0.64, blue: 0.94)
                Color(red: 1, green: 0.73, blue: 0)
            }
        }
        .frame(width: 20, height: 20)
    }
}

/// Google's "G": a ring in four colours and the bar.
private struct GoogleG: View {
    var body: some View {
        Canvas { context, size in
            let s = min(size.width, size.height) / 48
            let blue = Color(red: 0.259, green: 0.522, blue: 0.957)
            func arc(_ from: Double, _ to: Double, _ color: Color) {
                var p = Path()
                p.addArc(center: CGPoint(x: 24 * s, y: 24 * s), radius: 19 * s, startAngle: .degrees(from), endAngle: .degrees(to), clockwise: false)
                context.stroke(p, with: .color(color), style: StrokeStyle(lineWidth: 9.6 * s))
            }
            arc(205, 317, Color(red: 0.918, green: 0.263, blue: 0.208))
            arc(154, 206, Color(red: 0.984, green: 0.737, blue: 0.02))
            arc(50, 155, Color(red: 0.204, green: 0.659, blue: 0.325))
            arc(-4, 51, blue)
            context.fill(Path(CGRect(x: 24 * s, y: 19.7 * s, width: 23 * s, height: 9.2 * s)), with: .color(blue))
        }
    }
}
