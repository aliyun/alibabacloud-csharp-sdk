// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class CreateDataSourceRequest : TeaModel {
        /// <summary>
        /// <para>The connection configuration of the data source. Pass a JSON string. You must specify the lowercase field name <c>envType</c> and set it to <c>Dev</c> for the development environment or <c>Prod</c> for the production environment. Specify other fields based on the data source type and connection mode. For more information, see <a href="https://www.alibabacloud.com/help/en/dataworks/developer-reference/data-source-connection-information-connectionproperties/">ConnectionProperties</a>.</para>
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
        /// <para>The connection configuration mode. Valid values vary based on the <c>Type</c> parameter. For example, MySQL supports <c>InstanceMode</c> and <c>UrlMode</c>. The example shows the instance mode for Hologres over the Internet.</para>
        /// <para>This parameter is required.</para>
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
        /// <para>this is a holo datasource</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The name of the data source. The name can contain letters, digits, and underscores (_), and must start with a letter. It can be up to 60 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo_holo_datasource</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The ID of the DataWorks workspace. You can log on to the <a href="https://dataworks.console.aliyun.com/overview">DataWorks console</a> and go to the Workspace Management page to obtain the ID.</para>
        /// <para>This parameter identifies the DataWorks workspace for the API call.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

        /// <summary>
        /// <para>The type of the data source. More than 70 data source types are supported. For a list of data source types, see <a href="https://help.aliyun.com/document_detail/2852465.html">Data source types</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>hologres</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
