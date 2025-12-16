using UiPath.CodedWorkflows.DescriptorIntegration;

namespace AutomationTest.ObjectRepository
{
    public static class Descriptors
    {
        public static class __VoteFC___PersonalWorkSpace
        {
            static string _reference = "X2iYKOVWGk6yWpEp5bK3mw/GwOXLiDnpUOvg2_jfrt2MQ";
            public static _Implementation.___VoteFC___PersonalWorkSpace.__VoteFC___PersonalWorkSpace VoteFC___PersonalWorkSpace { get; private set; } = new _Implementation.___VoteFC___PersonalWorkSpace.__VoteFC___PersonalWorkSpace();
        }
    }
}

namespace AutomationTest._Implementation
{
    internal class ScreenDescriptorDefinition : IScreenDescriptorDefinition
    {
        public IScreenDescriptor Screen { get; set; }
        public string Reference { get; set; }
        public string DisplayName { get; set; }
    }

    internal class ElementDescriptorDefinition : IElementDescriptorDefinition
    {
        public IScreenDescriptor Screen { get; set; }
        public string Reference { get; set; }
        public string DisplayName { get; set; }
        public IElementDescriptor ParentElement { get; set; }
        public IElementDescriptor Element { get; set; }
    }

    namespace ___VoteFC___PersonalWorkSpace._VoteFC___PersonalWorkSpace
    {
        public class __Button : IElementDescriptor
        {
            private readonly IScreenDescriptor _screenDescriptor;
            private readonly IElementDescriptor _parentElementDescriptor;
            private readonly IElementDescriptorDefinition _elementDescriptor;

            public IElementDescriptorDefinition GetDefinition()
            {
                return _elementDescriptor;
            }

            public __Button(IScreenDescriptor screenDescriptor, IElementDescriptor parentElementDescriptor)
            {
                _screenDescriptor = screenDescriptor;
                _parentElementDescriptor = parentElementDescriptor;
                _elementDescriptor = new ElementDescriptorDefinition
                {
                    Reference = "X2iYKOVWGk6yWpEp5bK3mw/-xS5Bw45REiR1auEQ1LkGQ",
                    DisplayName = "Button",
                    Element = this,
                    ParentElement = _parentElementDescriptor,
                    Screen = screenDescriptor
                };
            }
        }
    }

    namespace ___VoteFC___PersonalWorkSpace._VoteFC___PersonalWorkSpace
    {
        public class __Button__Send_ : IElementDescriptor
        {
            private readonly IScreenDescriptor _screenDescriptor;
            private readonly IElementDescriptor _parentElementDescriptor;
            private readonly IElementDescriptorDefinition _elementDescriptor;

            public IElementDescriptorDefinition GetDefinition()
            {
                return _elementDescriptor;
            }

            public __Button__Send_(IScreenDescriptor screenDescriptor, IElementDescriptor parentElementDescriptor)
            {
                _screenDescriptor = screenDescriptor;
                _parentElementDescriptor = parentElementDescriptor;
                _elementDescriptor = new ElementDescriptorDefinition
                {
                    Reference = "X2iYKOVWGk6yWpEp5bK3mw/xTUWUBdmR0GumOAAbYQQQA",
                    DisplayName = "Button 'Send'",
                    Element = this,
                    ParentElement = _parentElementDescriptor,
                    Screen = screenDescriptor
                };
            }
        }
    }

    namespace ___VoteFC___PersonalWorkSpace
    {
        public class __VoteFC___PersonalWorkSpace : IScreenDescriptor
        {
            public IScreenDescriptorDefinition GetDefinition()
            {
                return _screenDescriptor;
            }

            private readonly ScreenDescriptorDefinition _screenDescriptor;

            public __VoteFC___PersonalWorkSpace()
            {
                _screenDescriptor = new ScreenDescriptorDefinition
                {
                    Reference = "X2iYKOVWGk6yWpEp5bK3mw/3m8YVVHRRUuh0oJSVcNG1w",
                    DisplayName = "VoteFC - PersonalWorkSpace",
                    Screen = this
                };
                Button = new _Implementation.___VoteFC___PersonalWorkSpace._VoteFC___PersonalWorkSpace.__Button(this, null);
                Button__Send_ = new _Implementation.___VoteFC___PersonalWorkSpace._VoteFC___PersonalWorkSpace.__Button__Send_(this, null);
            }

            public _Implementation.___VoteFC___PersonalWorkSpace._VoteFC___PersonalWorkSpace.__Button Button { get; private set; }
            public _Implementation.___VoteFC___PersonalWorkSpace._VoteFC___PersonalWorkSpace.__Button__Send_ Button__Send_ { get; private set; }
        }
    }
}