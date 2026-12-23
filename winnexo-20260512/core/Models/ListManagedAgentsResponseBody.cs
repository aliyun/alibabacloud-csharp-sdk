// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class ListManagedAgentsResponseBody : TeaModel {
        /// <summary>
        /// <para>The business execution status code. A value of 200 indicates success.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The summaries of the manageable digital employees on the current page. If no results are found, an empty array is returned.</para>
        /// </summary>
        [NameInMap("items")]
        [Validation(Required=false)]
        public List<ListManagedAgentsResponseBodyItems> Items { get; set; }
        public class ListManagedAgentsResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The ID of the digital employee, represented as a decimal string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456</para>
            /// </summary>
            [NameInMap("agentId")]
            [Validation(Required=false)]
            public string AgentId { get; set; }

            /// <summary>
            /// <para>The authorization mode. Valid values: SPECIFIED_USERS: Specified users. ALL_USERS: All users.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SPECIFIED_USERS</para>
            /// </summary>
            [NameInMap("authMode")]
            [Validation(Required=false)]
            public string AuthMode { get; set; }

            /// <summary>
            /// <para>The display name of the digital employee. Maximum length: 100 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sales Assistant</para>
            /// </summary>
            [NameInMap("displayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>The technical name of the graph. This parameter is empty when no graph is bound.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sales_graph</para>
            /// </summary>
            [NameInMap("graphName")]
            [Validation(Required=false)]
            public string GraphName { get; set; }

            /// <summary>
            /// <para>Indicates whether the digital employee is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("isActive")]
            [Validation(Required=false)]
            public bool? IsActive { get; set; }

            /// <summary>
            /// <para>The technical name of the digital employee, which is unique within the tenant.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sales_assistant</para>
            /// </summary>
            [NameInMap("operatingObjectName")]
            [Validation(Required=false)]
            public string OperatingObjectName { get; set; }

        }

        /// <summary>
        /// <para>The business result description. If the request fails, this parameter contains the error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The current page number. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("page")]
        [Validation(Required=false)]
        public long? Page { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Default value: 20. Maximum value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("pageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The tracking ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>019FF406-1B10-0065-A97D-2D1920C2A03D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of records within the authorization scope and filter conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("total")]
        [Validation(Required=false)]
        public long? Total { get; set; }

    }

}
