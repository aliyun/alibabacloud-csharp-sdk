// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class UpdateDataSourceRequest : TeaModel {
        /// <summary>
        /// <para>The connection configurations of the data source. Pass a JSON string. You must specify <c>envType</c>, which must be consistent with the current environment of the data source. Specify other fields based on the data source type and connection mode. For more information, see <a href="https://www.alibabacloud.com/help/en/dataworks/developer-reference/data-source-connection-information-connectionproperties/">Connection properties of data sources</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///   &quot;envType&quot;: &quot;Dev&quot;,
        ///   &quot;regionId&quot;: &quot;cn-beijing&quot;,
        ///   &quot;instanceId&quot;: &quot;hgprecn-cn-x0r3oun4k001&quot;,
        ///   &quot;database&quot;: &quot;testdb&quot;,
        ///   &quot;securityProtocol&quot;: &quot;authTypeNone&quot;,
        ///   &quot;authType&quot;: &quot;Executor&quot;
        /// }</para>
        /// </summary>
        [NameInMap("ConnectionProperties")]
        [Validation(Required=false)]
        public string ConnectionProperties { get; set; }

        /// <summary>
        /// <para>The connection configuration mode. If this parameter is not specified, the current mode of the data source is used. Example: Instance mode for Hologres over the Internet.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InstanceMode</para>
        /// </summary>
        [NameInMap("ConnectionPropertiesMode")]
        [Validation(Required=false)]
        public string ConnectionPropertiesMode { get; set; }

        /// <summary>
        /// <para>The description of the data source. The description can be up to 3,000 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The ID of the data source to be updated. Call the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListDataSources">ListDataSources</a> operation and obtain the data source ID for the corresponding environment from <c>PagingInfo.DataSources[].DataSource[].Id</c>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>16033</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The ID of the DataWorks workspace.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5678</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

    }

}
