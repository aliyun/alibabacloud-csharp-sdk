// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class ListAgentConnectionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The business status code. A value of 200 indicates success. A backend error code (ERR.* or InvalidParameter.*) indicates failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The list of application connections on the current page.</para>
        /// </summary>
        [NameInMap("items")]
        [Validation(Required=false)]
        public List<ListAgentConnectionsResponseBodyItems> Items { get; set; }
        public class ListAgentConnectionsResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>Indicates whether the current user can select this connection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("available")]
            [Validation(Required=false)]
            public bool? Available { get; set; }

            /// <summary>
            /// <para>The connection code of the application snippet.</para>
            /// 
            /// <b>Example:</b>
            /// <para>quickbi</para>
            /// </summary>
            [NameInMap("connectionCode")]
            [Validation(Required=false)]
            public string ConnectionCode { get; set; }

            /// <summary>
            /// <para>The environment identifier of the connection. If this field has a value, pass it along with the connection code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>env_101</para>
            /// </summary>
            [NameInMap("connectionId")]
            [Validation(Required=false)]
            public string ConnectionId { get; set; }

            /// <summary>
            /// <para>The description of the application connection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Query sales data</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The display name of the application connection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sales Report</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The connection status of the current user. Valid values: ACTIVE: connected. INACTIVE: pending configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ACTIVE</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The reason why the connection is unavailable and the suggested solution.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The connection is disabled. Enable it first</para>
            /// </summary>
            [NameInMap("unavailableReason")]
            [Validation(Required=false)]
            public string UnavailableReason { get; set; }

        }

        /// <summary>
        /// <para>The error message. This field is empty if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The current page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("page")]
        [Validation(Required=false)]
        public long? Page { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("pageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The request tracking ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>019FF406-1B10-0065-A97D-2D1920C2A03D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of visible connections that meet the filter conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("total")]
        [Validation(Required=false)]
        public long? Total { get; set; }

    }

}
