// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class AssetAnswerSSERequest : TeaModel {
        /// <summary>
        /// <para>The database ID. This parameter is optional. If you specify this parameter, the Q&amp;A is performed within the specified database. If you do not specify this parameter, tenant-level cross-database global Q&amp;A is performed. You can call the <a href="https://help.aliyun.com/document_detail/141873.html">ListDatabases</a> operation to obtain the database ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>78459741</para>
        /// </summary>
        [NameInMap("DbId")]
        [Validation(Required=false)]
        public string DbId { get; set; }

        /// <summary>
        /// <para>The name of the selected model. Only Qwen series models are supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwen-max</para>
        /// </summary>
        [NameInMap("Model")]
        [Validation(Required=false)]
        public string Model { get; set; }

        /// <summary>
        /// <para>The natural language question from the user.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Find the user table</para>
        /// </summary>
        [NameInMap("Query")]
        [Validation(Required=false)]
        public string Query { get; set; }

        /// <summary>
        /// <para>The request ID for the current Q&amp;A round. This ID is used in the requestId field of SSE events.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test_001</para>
        /// </summary>
        [NameInMap("QueryId")]
        [Validation(Required=false)]
        public string QueryId { get; set; }

        /// <summary>
        /// <para>The session ID. This ID is used to associate the context of multi-turn conversations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>48363552-225c-4c93-aeab-ea9b9d064b96</para>
        /// </summary>
        [NameInMap("SessionId")]
        [Validation(Required=false)]
        public string SessionId { get; set; }

    }

}
