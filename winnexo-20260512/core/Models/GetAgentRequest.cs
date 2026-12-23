// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class GetAgentRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the digital worker, represented as a decimal string. This parameter is mutually exclusive with operatingObjectName.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("agentId")]
        [Validation(Required=false)]
        public string AgentId { get; set; }

        /// <summary>
        /// <para>The platform application token issued by the console. When using an application proxy identity, specify the delegated user by opsUserId or opsUserCode based on the application configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>wn_app_xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("appToken")]
        [Validation(Required=false)]
        public string AppToken { get; set; }

        /// <summary>
        /// <para>The technical name of the graph used to distinguish historical workers with the same name. This parameter can be passed only when querying by operatingObjectName.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sales_graph</para>
        /// </summary>
        [NameInMap("graphName")]
        [Validation(Required=false)]
        public string GraphName { get; set; }

        /// <summary>
        /// <para>The technical name of the digital worker. This parameter is mutually exclusive with agentId. When querying historical workers with the same name, you can use this parameter together with graphName for precise positioning.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sales_assistant</para>
        /// </summary>
        [NameInMap("operatingObjectName")]
        [Validation(Required=false)]
        public string OperatingObjectName { get; set; }

        /// <summary>
        /// <para>The user code of the delegated user within the tenant. This parameter is used only when the proxy identity type of the application is source_uid.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alice</para>
        /// </summary>
        [NameInMap("opsUserCode")]
        [Validation(Required=false)]
        public string OpsUserCode { get; set; }

        /// <summary>
        /// <para>The WinNexo user ID of the delegated user. This parameter is used only when the proxy identity type of the application is winnexo_uid.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10001</para>
        /// </summary>
        [NameInMap("opsUserId")]
        [Validation(Required=false)]
        public string OpsUserId { get; set; }

        /// <summary>
        /// <para>The ID of the target tenant. If omitted, the default tenant of the caller is used. The caller must have access permissions for the tenant.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

    }

}
