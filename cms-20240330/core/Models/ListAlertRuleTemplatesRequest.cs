// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListAlertRuleTemplatesRequest : TeaModel {
        /// <summary>
        /// <para>The UUID of the alert rule template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a1b2c3d4-e5f6-7890-1234-567890abcdef</para>
        /// </summary>
        [NameInMap("alertRuleTemplateId")]
        [Validation(Required=false)]
        public string AlertRuleTemplateId { get; set; }

        /// <summary>
        /// <para>The business source (monitoring type). Valid values:</para>
        /// <list type="bullet">
        /// <item><description>CI: CloudInsight.</description></item>
        /// <item><description>CMS_ENT: Hybrid Cloud Monitoring.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CMS_ENT</para>
        /// </summary>
        [NameInMap("bizSource")]
        [Validation(Required=false)]
        public string BizSource { get; set; }

        /// <summary>
        /// <para>Specifies whether to include the detailed information of the templates. If this parameter is set to false, only the alertTemplateId, displayNameCn, displayNameEn, descriptionCn, and descriptionEn fields are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("includeDetails")]
        [Validation(Required=false)]
        public bool? IncludeDetails { get; set; }

        /// <summary>
        /// <para>The maximum number of results to return per request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The page number to query. The value starts from 1 and is passed as a string. When you query the next page based on the previous response, pass the page number before the first hyphen in the nextToken value of the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}
