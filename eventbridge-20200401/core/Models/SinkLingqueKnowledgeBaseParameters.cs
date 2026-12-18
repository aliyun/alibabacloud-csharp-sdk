// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eventbridge20200401.Models
{
    public class SinkLingqueKnowledgeBaseParameters : TeaModel {
        /// <summary>
        /// <para>The AgentKey of the Chatbot workspace, used to identify the workspace to which the target knowledge base belongs. You must obtain the AgentKey after your account is added to the whitelist by Chatbot. You can view the AgentKey in the Chatbot console.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1a2b3c4d5e6f****</para>
        /// </summary>
        [NameInMap("AgentKey")]
        [Validation(Required=false)]
        public string AgentKey { get; set; }

        /// <summary>
        /// <para>The category ID of the Chatbot knowledge base. The category must belong to the workspace specified by AgentKey. You can view the category ID in the Chatbot console. If the category ID does not exist or belongs to a different workspace, the Cat.NotFound.CatNotFound error is returned.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567</para>
        /// </summary>
        [NameInMap("CategoryId")]
        [Validation(Required=false)]
        public long? CategoryId { get; set; }

        /// <summary>
        /// <para>The document parsing and chunking configuration. This is a JSON string that follows the same format as the Config parameter of the Chatbot CreateDoc operation. If this parameter is not specified, the default parsing and chunking policy of Chatbot is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("Config")]
        [Validation(Required=false)]
        public string Config { get; set; }

        /// <summary>
        /// <para>The effective end time of the document. The time must be in UTC and in the same format as StartDate. If this parameter is not specified, the effective end time is not set or modified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2027-12-14T00:00:00Z</para>
        /// </summary>
        [NameInMap("EndDate")]
        [Validation(Required=false)]
        public string EndDate { get; set; }

        /// <summary>
        /// <para>The name of the Resource Access Management (RAM) role that EventBridge is authorized to assume under your account to access the Chatbot knowledge base. You must create the role in the RAM console and set the trusted service to Event Bus.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AliyunEventBridgeDefaultRole</para>
        /// </summary>
        [NameInMap("RoleName")]
        [Validation(Required=false)]
        public string RoleName { get; set; }

        /// <summary>
        /// <para>The effective start time of the document. The time must be in UTC and in the yyyy-MM-dd&quot;T&quot;HH:mm:ss&quot;Z&quot; format. If this parameter is not specified, the effective start time is not set or modified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-14T00:00:00Z</para>
        /// </summary>
        [NameInMap("StartDate")]
        [Validation(Required=false)]
        public string StartDate { get; set; }

        /// <summary>
        /// <para>The list of tag IDs. This parameter follows the same format as the TagIds parameter (List<Long>) of the Chatbot CreateDoc or SyncDoc operation. If a specified tag does not exist, the Gtag.NotFound.Tag error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[123,456]</para>
        /// </summary>
        [NameInMap("TagIds")]
        [Validation(Required=false)]
        public List<long?> TagIds { get; set; }

    }

}
