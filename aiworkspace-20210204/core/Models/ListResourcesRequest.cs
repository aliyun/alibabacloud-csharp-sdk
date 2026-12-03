// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AIWorkSpace20210204.Models
{
    public class ListResourcesRequest : TeaModel {
        /// <summary>
        /// <para>The name of the resource group. For more information about how to obtain the name of a resource group, see <a href="https://help.aliyun.com/document_detail/449143.html">ListResources</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>group</para>
        /// </summary>
        [NameInMap("GroupName")]
        [Validation(Required=false)]
        public string GroupName { get; set; }

        /// <summary>
        /// <para>The collection of label filter conditions, separated by commas. Only resources that meet all these label conditions are returned.</para>
        /// <para>Currently, only resources whose ProductType is set to ACS support filtering by this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>system.supported.dsw=true,system.supported.dlc=true</para>
        /// </summary>
        [NameInMap("Labels")]
        [Validation(Required=false)]
        public string Labels { get; set; }

        /// <summary>
        /// <para>The option. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ListResourceByWorkspace (default): Retrieves the list of resources in a workspace.</description></item>
        /// <item><description>ListResource: Retrieves the list of resources of a user.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ListResourceByWorkspace</para>
        /// </summary>
        [NameInMap("Option")]
        [Validation(Required=false)]
        public string Option { get; set; }

        /// <summary>
        /// <para>The page number of the resources. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page in a paged query. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b> This field is deprecated and will be removed. Use the ResourceType field instead.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MaxCompute</para>
        /// </summary>
        [NameInMap("ProductTypes")]
        [Validation(Required=false)]
        public string ProductTypes { get; set; }

        /// <summary>
        /// <para>The collection of quota IDs, separated by commas. Only resources that have all these quota IDs are returned.</para>
        /// <remarks>
        /// <para>Currently, only resources whose ResourceTypes is set to ACS support filtering by this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>quota-k<b><b><b>da,quota-cd</b></b></b>w</para>
        /// </summary>
        [NameInMap("QuotaIds")]
        [Validation(Required=false)]
        public string QuotaIds { get; set; }

        /// <summary>
        /// <para>The name of the resource. The name must meet the following requirements:</para>
        /// <list type="bullet">
        /// <item><description>The name must be 3 to 28 characters in length.</description></item>
        /// <item><description>The name must be unique within the same region.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>resource</para>
        /// </summary>
        [NameInMap("ResourceName")]
        [Validation(Required=false)]
        public string ResourceName { get; set; }

        /// <summary>
        /// <para>The list of resource types. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>MaxCompute: MaxCompute resources</para>
        /// </description></item>
        /// <item><description><para>ECS: general computing resources</para>
        /// </description></item>
        /// <item><description><para>Lingjun: Lingjun AI computing resources</para>
        /// </description></item>
        /// <item><description><para>ACS: ACS compute resources</para>
        /// </description></item>
        /// <item><description><para>FLINK: Flink resources</para>
        /// </description></item>
        /// <item><description><para>SelfManagedAckPro: ACK Pro unified management cluster resources</para>
        /// </description></item>
        /// <item><description><para>SelfManagedAckLingjun: ACK Lingjun unified management cluster resources</para>
        /// </description></item>
        /// <item><description><para>SelfManagedASI: ASI unified management cluster resources (third-party cloud)</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>MaxCompute</para>
        /// </summary>
        [NameInMap("ResourceTypes")]
        [Validation(Required=false)]
        public string ResourceTypes { get; set; }

        /// <summary>
        /// <para>Specifies whether to display detailed information. Currently, the detailed information includes the Quotas field. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true (default): Displays detailed information.</description></item>
        /// <item><description>false: Does not display detailed information.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Verbose")]
        [Validation(Required=false)]
        public bool? Verbose { get; set; }

        /// <summary>
        /// <para>The collection of fields to return, separated by commas. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Quota</description></item>
        /// <item><description>Label</description></item>
        /// <item><description>IsDefault</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Quota,IsDefault</para>
        /// </summary>
        [NameInMap("VerboseFields")]
        [Validation(Required=false)]
        public string VerboseFields { get; set; }

        /// <summary>
        /// <para>The workspace ID. For more information about how to obtain a workspace ID, see <a href="https://help.aliyun.com/document_detail/449124.html">ListWorkspaces</a>.</para>
        /// <list type="bullet">
        /// <item><description>If the Option parameter is set to ListResourceByWorkspace, this parameter is required.</description></item>
        /// <item><description>If the Option parameter is set to ListResource, you do not need to specify this parameter.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>123</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
