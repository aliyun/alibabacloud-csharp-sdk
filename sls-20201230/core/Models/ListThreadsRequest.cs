// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class ListThreadsRequest : TeaModel {
        /// <summary>
        /// <para>The list of filter conditions. You can filter threads by key-value pairs in the thread <c>attributes</c>, or by <c>title</c>, <c>status</c>, <c>workspace</c>, or <c>project</c>. Multiple conditions are combined with the logical AND operator.</para>
        /// </summary>
        [NameInMap("filter")]
        [Validation(Required=false)]
        public List<ListThreadsRequestFilter> Filter { get; set; }
        public class ListThreadsRequestFilter : TeaModel {
            /// <summary>
            /// <para>The name of the filter field or the property key in <c>attributes</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>contextModel</para>
            /// </summary>
            [NameInMap("key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The value to match for the filter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>my-context-model</para>
            /// </summary>
            [NameInMap("value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether to include threads that are automatically created by missions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("includeMission")]
        [Validation(Required=false)]
        public bool? IncludeMission { get; set; }

        /// <summary>
        /// <para>The maximum number of threads to return per page. Maximum value: 200.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public long? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination cursor. Pass the nextToken value returned in the previous response to retrieve the next page. You do not need to specify this parameter for the first query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>e81493d42a7d212810e0ac****</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>Filters threads by status. The valid values are the same as the status values in the response, such as active.</para>
        /// 
        /// <b>Example:</b>
        /// <para>active</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>Filters threads by thread ID. Use this parameter to query a specific thread.</para>
        /// 
        /// <b>Example:</b>
        /// <para>thread-tiirv9-irwdoal8t4rm</para>
        /// </summary>
        [NameInMap("threadId")]
        [Validation(Required=false)]
        public string ThreadId { get; set; }

    }

}
