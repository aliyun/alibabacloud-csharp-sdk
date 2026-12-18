// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eventbridge20200401.Models
{
    public class SourceDingTalkDocsParameters : TeaModel {
        /// <summary>
        /// <para>The AppKey (Client ID) of the DingTalk internal enterprise application, obtained after creating an application on the DingTalk Open Platform.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dingxxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("AppKey")]
        [Validation(Required=false)]
        public string AppKey { get; set; }

        /// <summary>
        /// <para>The AppSecret (Client Secret) of the DingTalk internal enterprise application, obtained after creating an application on the DingTalk Open Platform.</para>
        /// 
        /// <b>Example:</b>
        /// <para>yO3hEYiSjkBVxxxx</para>
        /// </summary>
        [NameInMap("AppSecret")]
        [Validation(Required=false)]
        public string AppSecret { get; set; }

        /// <summary>
        /// <para>The document load mode. Valid values: block (split by first-level blocks, one event per document block, supports block-level resumption within the document) and single (one event per entire document). Default value: single.</para>
        /// 
        /// <b>Example:</b>
        /// <para>single</para>
        /// </summary>
        [NameInMap("LoadMode")]
        [Validation(Required=false)]
        public string LoadMode { get; set; }

        /// <summary>
        /// <para>The userId of the operator, which can be viewed in the address book of the DingTalk Admin Console and must be a member of the target knowledge base. The connector automatically exchanges it for a unionId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>012345678901234567</para>
        /// </summary>
        [NameInMap("UserId")]
        [Validation(Required=false)]
        public string UserId { get; set; }

        /// <summary>
        /// <para>The name of the DingTalk knowledge base, which requires an exact match.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Product Documentation Center</para>
        /// </summary>
        [NameInMap("WorkspaceName")]
        [Validation(Required=false)]
        public string WorkspaceName { get; set; }

    }

}
