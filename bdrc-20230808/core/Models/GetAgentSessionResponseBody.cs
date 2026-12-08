// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BDRC20230808.Models
{
    public class GetAgentSessionResponseBody : TeaModel {
        /// <summary>
        /// <para>The session details.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetAgentSessionResponseBodyData Data { get; set; }
        public class GetAgentSessionResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The archiving time in epoch seconds. A value of 0 indicates that the session is not archived.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("ArchivedTime")]
            [Validation(Required=false)]
            public long? ArchivedTime { get; set; }

            /// <summary>
            /// <para>The creation time in epoch seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1764835200</para>
            /// </summary>
            [NameInMap("CreatedTime")]
            [Validation(Required=false)]
            public long? CreatedTime { get; set; }

            /// <summary>
            /// <para>The last message time in epoch seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1764835200</para>
            /// </summary>
            [NameInMap("LastMessageTime")]
            [Validation(Required=false)]
            public long? LastMessageTime { get; set; }

            /// <summary>
            /// <para>The session ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sess_00***i62s</para>
            /// </summary>
            [NameInMap("SessionId")]
            [Validation(Required=false)]
            public string SessionId { get; set; }

            /// <summary>
            /// <para>The session title.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ECS file *** consultation</para>
            /// </summary>
            [NameInMap("Title")]
            [Validation(Required=false)]
            public string Title { get; set; }

        }

        /// <summary>
        /// <para>The unique ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>700683DE-***-7DF9</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
