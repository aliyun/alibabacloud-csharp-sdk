// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class BatchGetMediasRequest : TeaModel {
        /// <summary>
        /// <para>The validity period of the authenticated file access URL. Unit: seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3600</para>
        /// </summary>
        [NameInMap("AuthTimeout")]
        [Validation(Required=false)]
        public long? AuthTimeout { get; set; }

        /// <summary>
        /// <para>The business configurations in JSON string format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;test&quot;:&quot;codex&quot;}</para>
        /// </summary>
        [NameInMap("BizConfig")]
        [Validation(Required=false)]
        public string BizConfig { get; set; }

        /// <summary>
        /// <para>Specifies whether to query public media assets.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IsPublicAsset")]
        [Validation(Required=false)]
        public bool? IsPublicAsset { get; set; }

        /// <summary>
        /// <para>The IDs of all media assets to be queried, separated by commas.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b><b>b48fb04483915d4f2cd8</b></b></b>,<b><b><b>c48fb37407365d4f2cd8</b></b></b></para>
        /// </summary>
        [NameInMap("MediaIds")]
        [Validation(Required=false)]
        public string MediaIds { get; set; }

        /// <summary>
        /// <para>The project ID, used to filter media assets under a specified project. If both ProjectId and ProductionId in BizConfig are specified, ProjectId takes precedence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pd_123456</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public string ProjectId { get; set; }

        /// <summary>
        /// <para>The custom unique identifiers defined by the customer.</para>
        /// 
        /// <b>Example:</b>
        /// <para>md435<b><b>36754,md435</b></b>34138</para>
        /// </summary>
        [NameInMap("ReferenceIds")]
        [Validation(Required=false)]
        public string ReferenceIds { get; set; }

        /// <summary>
        /// <para>Specifies whether to return dynamic metadata.</para>
        /// </summary>
        [NameInMap("ReturnDynamicMeta")]
        [Validation(Required=false)]
        public bool? ReturnDynamicMeta { get; set; }

    }

}
