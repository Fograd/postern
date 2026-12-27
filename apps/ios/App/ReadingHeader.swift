import PosternKit
import SwiftUI

/// What stays in view above a message while it scrolls (Settings ▸ Appearance). Kept on this
/// device: a large screen has room for what a phone needs for the text.
enum ReadingHeader: String, CaseIterable, Identifiable {
    /// Everything scrolls.
    case scrolls
    /// The subject and the mailbox stay.
    case subject
    /// Subject, sender and notes stay; only the message scrolls.
    case everything

    static let key = "readingHeader"

    var id: Self { self }

    var title: LocalizedStringKey {
        switch self {
        case .scrolls: "Scrolls with the message"
        case .subject: "Subject stays"
        case .everything: "Subject and sender stay"
        }
    }
}
