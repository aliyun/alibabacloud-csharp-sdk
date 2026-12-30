// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListAlertRuleTemplateShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The filter condition for the alert type. Performs an exact match on the alertType of the template. Examples: SLS, APM, Prometheus, CMS, and RUM.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CMS</para>
        /// </summary>
        [NameInMap("alertType")]
        [Validation(Required=false)]
        public string AlertType { get; set; }

        /// <summary>
        /// <para>The filter condition for the data source type. Performs an exact match and ignores case. A non-empty filter.datasourceType.eq in filterBody takes precedence over this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PROMETHEUS</para>
        /// </summary>
        [NameInMap("datasource")]
        [Validation(Required=false)]
        public string Datasource { get; set; }

        /// <summary>
        /// <para>The combined filter conditions in the form of a JSON string. Supports filter.datasourceType.eq, as well as entityDomain.eq, entityType.in, entityType.notIn, namespace.eq, and productCategory.eq under filter.observeResourceConfig. Conditions at the same level are combined by using the AND logic. Non-empty conditions for the data source, namespace, and service category take precedence over the corresponding query parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;filter&quot;:{&quot;datasourceType&quot;:{&quot;eq&quot;:&quot;PROMETHEUS&quot;}}}</para>
        /// </summary>
        [NameInMap("filterBody")]
        [Validation(Required=false)]
        public string FilterBody { get; set; }

        /// <summary>
        /// <para>The source of the template. A value of 0 indicates custom templates of the current user, including synchronized ARMS templates. A value of 1 indicates system templates. Default value: 0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("isSystem")]
        [Validation(Required=false)]
        public int? IsSystem { get; set; }

        /// <summary>
        /// <para>The compatible label filter parameter. The value is a JSON object string consisting of label key-value pairs. Multiple key-value pairs must be matched at the same time. If the labels parameter is also specified and not empty, the labels parameter takes precedence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;env&quot;:&quot;prod&quot;}</para>
        /// </summary>
        [NameInMap("label")]
        [Validation(Required=false)]
        public string Label { get; set; }

        /// <summary>
        /// <para>The label filter condition.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;env&quot;:&quot;prod&quot;}</para>
        /// </summary>
        [NameInMap("labels")]
        [Validation(Required=false)]
        public string Labels { get; set; }

        /// <summary>
        /// <para>The display language for system templates. This parameter takes effect only when isSystem is set to 1. A value of zh indicates Chinese, and en indicates English. Default value: zh. Values such as en-US and en_US are also processed as English. Other values fall back to Chinese.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>This parameter is not used for pagination in the current template query. Use pageSize to specify the number of items per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The CloudMonitor product namespace of the template. Performs an exact match based on the value. If this parameter is not specified, no filtering is performed based on the namespace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs_ecs_dashboard</para>
        /// </summary>
        [NameInMap("namespace")]
        [Validation(Required=false)]
        public string Namespace { get; set; }

        /// <summary>
        /// <para>This parameter is not used for pagination in the current template query. Use pageNumber to specify the page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Mit2bmtzZGpodDQzby01dTQ5OHU2aGZkanMma2J2Z2ZqZXI=</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The page number for the paging query. Default value: 1. If you specify 0, the value is processed as 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("pageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of templates to return per page. Default value: 20. If you specify a value less than 1, the value is processed as 20. If you specify a value greater than 100, the value is processed as 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("pageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The cloud service category of the template. Performs an exact match based on the value. If this parameter is not specified, no filtering is performed based on the service category.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs</para>
        /// </summary>
        [NameInMap("productCategory")]
        [Validation(Required=false)]
        public string ProductCategory { get; set; }

        /// <summary>
        /// <para>The exact filter condition based on the resource group to which the custom v2 template belongs. This condition is executed together with tag and business conditions before pagination. System and Runbook templates do not match resource group conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-example</para>
        /// </summary>
        [NameInMap("resourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The keyword for filtering applicable scenarios of the template. Performs a partial match on the scenario content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Runbook</para>
        /// </summary>
        [NameInMap("scenes")]
        [Validation(Required=false)]
        public string Scenes { get; set; }

        /// <summary>
        /// <para>The historical compatibility parameter. This parameter is not used for filtering and does not change the response format. The returned ruleConfigs uniformly use the v2 format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v2</para>
        /// </summary>
        [NameInMap("schemaVersion")]
        [Validation(Required=false)]
        public string SchemaVersion { get; set; }

        /// <summary>
        /// <para>The filter condition for the template subtype. Performs an exact match on the subType of the template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs.ecs.instance</para>
        /// </summary>
        [NameInMap("subType")]
        [Validation(Required=false)]
        public string SubType { get; set; }

        /// <summary>
        /// <para>The JSON array of user tags, such as [{&quot;key&quot;:&quot;env&quot;,&quot;value&quot;:&quot;prod&quot;}]. You can specify up to 20 tags. The key and value can be up to 64 characters in length. The key cannot be empty, duplicate, start with an underscore (_), or be acs:rm:rgId. All tag and resource group conditions are matched by using the exact AND logic and are executed together with existing business filters before pagination. System and Runbook templates do not match tag conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;key&quot;:&quot;env&quot;,&quot;value&quot;:&quot;prod&quot;}]</para>
        /// </summary>
        [NameInMap("tags")]
        [Validation(Required=false)]
        public string TagsShrink { get; set; }

        /// <summary>
        /// <para>The keyword for filtering template names. Performs a partial match on the template name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ECS CPU usage alert template</para>
        /// </summary>
        [NameInMap("templateName")]
        [Validation(Required=false)]
        public string TemplateName { get; set; }

        /// <summary>
        /// <para>The UUID of the template. If this parameter is not empty, an exact query is performed based on the UUID, and other filter and pagination conditions are ignored. Only templates that you have permissions to read are returned, and a maximum of one result is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>template-2a5f9e12-9e4c-4eb4-96e5-22f64e46b213</para>
        /// </summary>
        [NameInMap("uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

    }

}
