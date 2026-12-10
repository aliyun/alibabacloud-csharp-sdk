// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Appstream_center20210901.Models
{
    public class ListModelProviderTemplatesShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The Agent platform.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ENTERPRISE</para>
        /// </summary>
        [NameInMap("AgentPlatform")]
        [Validation(Required=false)]
        public string AgentPlatform { get; set; }

        /// <summary>
        /// <para>The name of the Agent provider.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OpenClaw</para>
        /// </summary>
        [NameInMap("AgentProvider")]
        [Validation(Required=false)]
        public string AgentProvider { get; set; }

        /// <summary>
        /// <para>The business type. Not all business types are supported. Only specific BizType values are supported. Refer to the valid values for details.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("BizType")]
        [Validation(Required=false)]
        public int? BizType { get; set; }

        /// <summary>
        /// <para>The filter for the model group ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mt-xxxx</para>
        /// </summary>
        [NameInMap("ModelTemplateId")]
        [Validation(Required=false)]
        public string ModelTemplateId { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Entering 0 or 1 returns the same result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The filter for the model provider name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>bailian</para>
        /// </summary>
        [NameInMap("ProviderName")]
        [Validation(Required=false)]
        public string ProviderName { get; set; }

        /// <summary>
        /// <para>The filter for the model provider template IDs.</para>
        /// </summary>
        [NameInMap("ProviderTemplateIds")]
        [Validation(Required=false)]
        public string ProviderTemplateIdsShrink { get; set; }

        /// <summary>
        /// <para>Filters by provider type. Valid values: WuyingPlan, WuyingCredit, Managed, Custom, WuyingPreset, and WuyingRouting. The results match any of the selected types. If this parameter is not specified or is an empty array, no filtering by type is applied. If only WuyingPlan is selected and no filtering by model group or configuration ID is applied, only the latest matching configuration is displayed, and TotalCount is 0 or 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;Managed&quot;,&quot;Custom&quot;]</para>
        /// </summary>
        [NameInMap("ProviderTypes")]
        [Validation(Required=false)]
        public List<string> ProviderTypes { get; set; }

    }

}
