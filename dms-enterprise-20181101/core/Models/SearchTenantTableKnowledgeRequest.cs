// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class SearchTenantTableKnowledgeRequest : TeaModel {
        /// <summary>
        /// <para>The database ID. This parameter is optional. If you specify this parameter, the system searches for tables within the specified database. If you do not specify this parameter, the system searches for tables across databases at the tenant level.</para>
        /// 
        /// <b>Example:</b>
        /// <para>78459741</para>
        /// </summary>
        [NameInMap("DbId")]
        [Validation(Required=false)]
        public string DbId { get; set; }

        /// <summary>
        /// <para>The maximum number of table knowledge entries to return. Default value: 20. Maximum value: 50.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("Limit")]
        [Validation(Required=false)]
        public int? Limit { get; set; }

        /// <summary>
        /// <para>The name of the selected model. Only Qwen series models are supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwen-plus</para>
        /// </summary>
        [NameInMap("Model")]
        [Validation(Required=false)]
        public string Model { get; set; }

        /// <summary>
        /// <para>The description for searching tables by using natural language.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Help me find tables related to user orders</para>
        /// </summary>
        [NameInMap("Query")]
        [Validation(Required=false)]
        public string Query { get; set; }

        /// <summary>
        /// <para>The session ID. This parameter is optional.</para>
        /// 
        /// <b>Example:</b>
        /// <para>48363552-225c-4c93-aeab-ea9b9d064b96</para>
        /// </summary>
        [NameInMap("SessionId")]
        [Validation(Required=false)]
        public string SessionId { get; set; }

    }

}
