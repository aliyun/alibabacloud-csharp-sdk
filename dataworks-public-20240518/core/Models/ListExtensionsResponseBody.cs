// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListExtensionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The paginated results of custom extensions.</para>
        /// </summary>
        [NameInMap("PagingInfo")]
        [Validation(Required=false)]
        public ListExtensionsResponseBodyPagingInfo PagingInfo { get; set; }
        public class ListExtensionsResponseBodyPagingInfo : TeaModel {
            /// <summary>
            /// <para>The list of custom extensions on the current page. An empty array is returned if the page number exceeds the total number of pages.</para>
            /// </summary>
            [NameInMap("Extensions")]
            [Validation(Required=false)]
            public List<ListExtensionsResponseBodyPagingInfoExtensions> Extensions { get; set; }
            public class ListExtensionsResponseBodyPagingInfoExtensions : TeaModel {
                /// <summary>
                /// <para>The list of extension point events bound to the extension.</para>
                /// </summary>
                [NameInMap("BindEventList")]
                [Validation(Required=false)]
                public List<ListExtensionsResponseBodyPagingInfoExtensionsBindEventList> BindEventList { get; set; }
                public class ListExtensionsResponseBodyPagingInfoExtensionsBindEventList : TeaModel {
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
                /// <para>The unique code of the extension. You can use this code to query details or enable and disable the extension in a workspace.</para>
                /// 
                /// <b>Example:</b>
                /// <para>a12bc3456789426e9f013ab456789def</para>
                /// </summary>
                [NameInMap("ExtensionCode")]
                [Validation(Required=false)]
                public string ExtensionCode { get; set; }

                /// <summary>
                /// <para>The description of the extension.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Check whether the code meets team specifications before submitting an SQL file</para>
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
                /// <para>The user ID of the extension owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>21323672****5500</para>
                /// </summary>
                [NameInMap("Owner")]
                [Validation(Required=false)]
                public string Owner { get; set; }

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
            /// <para>The current page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageNumber")]
            [Validation(Required=false)]
            public int? PageNumber { get; set; }

            /// <summary>
            /// <para>The maximum number of records returned per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of custom extensions that meet the query conditions across all pages.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the request. Provide this value when you troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4BFA702A-9F6B-4ACF-81B5-0E6EF10EE821</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
