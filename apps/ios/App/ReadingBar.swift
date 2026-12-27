import PosternKit
import SwiftUI

/// How the buttons below an open message look on a phone (Settings ▸ Appearance). Kept on this
/// device: it is about this screen, and the wide layout has the buttons at the top.
enum ReadingBar: String, CaseIterable, Identifiable {
    /// Archive, Trash, Move and Snooze on one bar, Reply on its own.
    case replyApart
    /// All five on one bar.
    case oneBar
    /// A circle each.
    case separate

    static let key = "readingBar"

    var id: Self { self }

    var title: LocalizedStringKey {
        switch self {
        case .replyApart: "Reply on its own"
        case .oneBar: "One bar"
        case .separate: "Separate"
        }
    }

    static let symbols = ["archivebox", "trash", "folder", "clock", "arrowshape.turn.up.left"]

    /// The symbols that share a background.
    var groups: [[String]] {
        let all = Self.symbols
        return switch self {
        case .replyApart: [Array(all.dropLast()), [all[4]]]
        case .oneBar: [all]
        case .separate: all.map { [$0] }
        }
    }
}

/// The three looks side by side, each as a small drawing of a message with its buttons.
struct ReadingBarPicker: View {
    @AppStorage(ReadingBar.key) private var chosen = ReadingBar.replyApart

    var body: some View {
        HStack(alignment: .top, spacing: Gap.m) {
            ForEach(ReadingBar.allCases) { bar in
                let on = chosen == bar
                Button { chosen = bar } label: {
                    VStack(spacing: Gap.s) {
                        ReadingBarPreview(bar: bar, chosen: on)
                        Text(bar.title)
                            .font(.footnote.weight(on ? .semibold : .regular))
                            .foregroundStyle(on ? Color.primary : Ink.quiet)
                            .multilineTextAlignment(.center)
                    }
                    .frame(maxWidth: .infinity)
                    .contentShape(Rectangle())
                }
                .buttonStyle(.plain)
                .accessibilityLabel(Text(bar.title))
                .accessibilityAddTraits(on ? .isSelected : [])
            }
        }
        .frame(maxWidth: 420)
        .padding(.vertical, Gap.s)
    }
}

private struct ReadingBarPreview: View {
    let bar: ReadingBar
    let chosen: Bool

    var body: some View {
        VStack(alignment: .leading, spacing: Gap.xs) {
            line(0.7, strong: true)
            line(1)
            line(0.9)
            line(0.5)
            Spacer(minLength: 0)
            HStack(spacing: 0) {
                ForEach(Array(bar.groups.enumerated()), id: \.offset) { n, symbols in
                    if n > 0 { Spacer(minLength: 0) }
                    HStack(spacing: 0) {
                        ForEach(symbols, id: \.self) { symbol in
                            Image(systemName: symbol)
                                .font(.system(size: 8, weight: .medium))
                                .frame(maxWidth: bar == .oneBar ? .infinity : 14)
                        }
                    }
                    .foregroundStyle(.tint)
                    .frame(height: 16)
                    .padding(.horizontal, symbols.count > 1 ? Gap.xxs : 1)
                    .background(Color(uiColor: .secondarySystemBackground), in: Capsule())
                    .overlay { Capsule().strokeBorder(Color(uiColor: .separator), lineWidth: 0.5) }
                }
            }
        }
        .padding(Gap.s)
        .frame(height: 104)
        .frame(maxWidth: .infinity)
        .background(Color(uiColor: .systemBackground), in: RoundedRectangle(cornerRadius: Radius.card))
        .overlay {
            RoundedRectangle(cornerRadius: Radius.card)
                .strokeBorder(chosen ? AnyShapeStyle(.tint) : AnyShapeStyle(Color(uiColor: .separator)), lineWidth: chosen ? 2 : 1)
        }
        .accessibilityHidden(true)
    }

    private func line(_ share: CGFloat, strong: Bool = false) -> some View {
        Capsule()
            .fill(Color.primary.opacity(strong ? 0.45 : 0.16))
            .frame(height: strong ? 4 : 2)
            .containerRelativeWidth(share)
    }
}

private extension View {
    /// A share of the width offered.
    func containerRelativeWidth(_ share: CGFloat) -> some View {
        scaleEffect(x: share, anchor: .leading)
    }
}
