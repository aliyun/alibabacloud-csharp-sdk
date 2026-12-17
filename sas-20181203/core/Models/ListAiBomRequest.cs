// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListAiBomRequest : TeaModel {
        /// <summary>
        /// <para>The name of the BOM asset, which is the asset subtype identifier. Fuzzy match is supported. The translated name is also reverse-looked up as an identifier for matching based on the Lang parameter. Sample values: ecsInstance, serverless, linJun, ecsImage, ecsSnapshot, containerImage, pai, modelArts, tiOne, sageMaker, azureAiService, and azureMachineLearning. For AI services and tools, specify the specific service or tool name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecsInstance</para>
        /// </summary>
        [NameInMap("BomName")]
        [Validation(Required=false)]
        public string BomName { get; set; }

        /// <summary>
        /// <para>The BOM type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: AI workload.</description></item>
        /// <item><description><b>1</b>: AI image artifact.</description></item>
        /// <item><description><b>2</b>: AI development and training.</description></item>
        /// <item><description><b>3</b>: AI service.</description></item>
        /// <item><description><b>4</b>: AI tool and component.
        /// If you do not specify this parameter, all types are queried.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("BomType")]
        [Validation(Required=false)]
        public long? BomType { get; set; }

        /// <summary>
        /// <para>The page number of the current page. Default value: 1. This parameter takes effect only when the value is greater than 0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>Specifies the language type for requests and response messages. Default value: <b>zh</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese.</description></item>
        /// <item><description><b>en</b>: English.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The maximum number of entries per page for token-based pagination. This is a reserved parameter and does not take effect in the current version. Use CurrentPage and PageSize for pagination.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for token-based pagination. This is a reserved parameter and does not take effect in the current version. Use CurrentPage and PageSize for pagination.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-next-token</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page. Default value: 20. This parameter takes effect only when the value is greater than 0 and does not exceed 100. Otherwise, the default value 20 is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>Specifies whether to filter records by risk status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>YES</b>: Returns only records with risks.</description></item>
        /// <item><description><b>NO</b>: Returns only records without risks.
        /// If you do not specify this parameter, no filtering is performed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>YES</para>
        /// </summary>
        [NameInMap("RiskStatus")]
        [Validation(Required=false)]
        public string RiskStatus { get; set; }

    }

}
