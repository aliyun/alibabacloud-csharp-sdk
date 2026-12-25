// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetExtensionResponseBody : TeaModel {
        /// <summary>
        /// <para>The detailed information about the extension. This object may not be returned if the specified code does not exist.</para>
        /// </summary>
        [NameInMap("Extension")]
        [Validation(Required=false)]
        public GetExtensionResponseBodyExtension Extension { get; set; }
        public class GetExtensionResponseBodyExtension : TeaModel {
            /// <summary>
            /// <para>The list of extension point events bound to the extension.</para>
            /// </summary>
            [NameInMap("BindEventList")]
            [Validation(Required=false)]
            public List<GetExtensionResponseBodyExtensionBindEventList> BindEventList { get; set; }
            public class GetExtensionResponseBodyExtensionBindEventList : TeaModel {
                /// <summary>
                /// <para>The code of the extension point event. You can use this value as the EventCode parameter for ListEnabledExtensionsForProject.</para>
                /// 
                /// <b>Example:</b>
                /// <para>commit-file</para>
                /// </summary>
                [NameInMap("EventCode")]
                [Validation(Required=false)]
                public string EventCode { get; set; }

                /// <summary>
                /// <para>The name of the extension point event.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Pre-submission event for a file</para>
                /// </summary>
                [NameInMap("EventName")]
                [Validation(Required=false)]
                public string EventName { get; set; }

            }

            /// <summary>
            /// <para>The URL of the details page configured by the extension developer to view check details.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://example.com/sql-check/details">https://example.com/sql-check/details</a></para>
            /// </summary>
            [NameInMap("DetailUrl")]
            [Validation(Required=false)]
            public string DetailUrl { get; set; }

            /// <summary>
            /// <para>The list of categories to which the events bound to the extension belong.</para>
            /// </summary>
            [NameInMap("EventCategoryList")]
            [Validation(Required=false)]
            public List<GetExtensionResponseBodyExtensionEventCategoryList> EventCategoryList { get; set; }
            public class GetExtensionResponseBodyExtensionEventCategoryList : TeaModel {
                /// <summary>
                /// <para>The code of the event category. A single category can contain multiple extension point events.</para>
                /// 
                /// <b>Example:</b>
                /// <para>file-change</para>
                /// </summary>
                [NameInMap("CategoryCode")]
                [Validation(Required=false)]
                public string CategoryCode { get; set; }

                /// <summary>
                /// <para>The name of the event category.</para>
                /// 
                /// <b>Example:</b>
                /// <para>File change</para>
                /// </summary>
                [NameInMap("CategoryName")]
                [Validation(Required=false)]
                public string CategoryName { get; set; }

            }

            /// <summary>
            /// <para>The unique code of the extension. You can use this code to query details, or enable or disable the extension in a workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>a12bc3456789426e9f013ab456789def</para>
            /// </summary>
            [NameInMap("ExtensionCode")]
            [Validation(Required=false)]
            public string ExtensionCode { get; set; }

            /// <summary>
            /// <para>The feature description of the extension.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Checks whether the code complies with team specifications before an SQL file is submitted</para>
            /// </summary>
            [NameInMap("ExtensionDesc")]
            [Validation(Required=false)]
            public string ExtensionDesc { get; set; }

            /// <summary>
            /// <para>The name of the extension.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SQL submission specification check</para>
            /// </summary>
            [NameInMap("ExtensionName")]
            [Validation(Required=false)]
            public string ExtensionName { get; set; }

            /// <summary>
            /// <para>The URL of the help documentation for the extension.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://example.com/sql-check/guide">https://example.com/sql-check/guide</a></para>
            /// </summary>
            [NameInMap("HelpDocUrl")]
            [Validation(Required=false)]
            public string HelpDocUrl { get; set; }

            /// <summary>
            /// <para>The extension options defined by the developer, represented as a JSON string. For more information, see <a href="https://www.alibabacloud.com/help/en/dataworks/user-guide/define-options-for-an-extension">Define options for an extension</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;type&quot;:&quot;object&quot;,&quot;properties&quot;:{&quot;maxLength&quot;:{&quot;type&quot;:&quot;string&quot;,&quot;title&quot;:&quot;Maximum SQL length&quot;,&quot;x-decorator&quot;:&quot;FormItem&quot;,&quot;x-component&quot;:&quot;Input&quot;}}}</para>
            /// </summary>
            [NameInMap("OptionSetting")]
            [Validation(Required=false)]
            public string OptionSetting { get; set; }

            /// <summary>
            /// <para>The parameter settings of the extension, which can be used to limit the scope of application. For more information, see <a href="https://www.alibabacloud.com/help/en/dataworks/user-guide/configure-extension-parameters">Configure extension parameters</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>extension.project.disabled=123458</para>
            /// </summary>
            [NameInMap("ParameterSetting")]
            [Validation(Required=false)]
            public string ParameterSetting { get; set; }

            /// <summary>
            /// <para>The ID of the test workspace specified during extension registration. To check whether the extension applies in a workspace, use the ID of the target workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123457</para>
            /// </summary>
            [NameInMap("ProjectTesting")]
            [Validation(Required=false)]
            public long? ProjectTesting { get; set; }

            /// <summary>
            /// <para>The status of the extension. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>0: testing.</description></item>
            /// <item><description>1: online.</description></item>
            /// <item><description>2: disabled.</description></item>
            /// <item><description>3: invalid.</description></item>
            /// <item><description>4: pending approval.</description></item>
            /// <item><description>5: approved.</description></item>
            /// <item><description>6: rejected.
            /// To check whether the extension is enabled in a workspace, call the ListEnabledExtensionsForProject operation.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public int? Status { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the request. Provide this value when you troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4BFA702A-9F6B-4ACF-81B5-0E6EF10EE822</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
