// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class RLJobDataSourceConfig : TeaModel {
        /// <summary>
        /// <para>智算 CPFS 接入点 ID</para>
        /// 
        /// <b>Example:</b>
        /// <para>ap-example</para>
        /// </summary>
        [NameInMap("AccessPointId")]
        [Validation(Required=false)]
        public string AccessPointId { get; set; }

        /// <summary>
        /// <para>数据源 ID，与 Uri、ModelId 三选一</para>
        /// 
        /// <b>Example:</b>
        /// <para>d-gx8xxxxx</para>
        /// </summary>
        [NameInMap("DataSourceId")]
        [Validation(Required=false)]
        public string DataSourceId { get; set; }

        /// <summary>
        /// <para>数据源版本</para>
        /// 
        /// <b>Example:</b>
        /// <para>v1</para>
        /// </summary>
        [NameInMap("DataSourceVersion")]
        [Validation(Required=false)]
        public string DataSourceVersion { get; set; }

        /// <summary>
        /// <para>是否启用数据缓存</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EnableCache")]
        [Validation(Required=false)]
        public bool? EnableCache { get; set; }

        /// <summary>
        /// <para>要挂载的 ModelGallery 模型 ID，使用有权访问的模型最新版本。与 DataSourceId、Uri 三选一；模型挂载仅支持只读访问。</para>
        /// 
        /// <b>Example:</b>
        /// <para>model-v63llpfh7u824imbni</para>
        /// </summary>
        [NameInMap("ModelId")]
        [Validation(Required=false)]
        public string ModelId { get; set; }

        /// <summary>
        /// <para>挂载访问模式</para>
        /// 
        /// <b>Example:</b>
        /// <para>RO</para>
        /// </summary>
        [NameInMap("MountAccess")]
        [Validation(Required=false)]
        public string MountAccess { get; set; }

        /// <summary>
        /// <para>工作容器内的绝对挂载路径，RLJob 数据源必填</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/mnt/input</para>
        /// </summary>
        [NameInMap("MountPath")]
        [Validation(Required=false)]
        public string MountPath { get; set; }

        /// <summary>
        /// <para>数据源扩展配置</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("Options")]
        [Validation(Required=false)]
        public string Options { get; set; }

        /// <summary>
        /// <para>访问该数据源使用的 RAM 角色 ARN</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::1872xxxxxxxxx:role/account-pai-prod</para>
        /// </summary>
        [NameInMap("RoleArn")]
        [Validation(Required=false)]
        public string RoleArn { get; set; }

        /// <summary>
        /// <para>访问数据源使用的角色链 JSON 字符串</para>
        /// 
        /// <b>Example:</b>
        /// <para>[]</para>
        /// </summary>
        [NameInMap("RoleChain")]
        [Validation(Required=false)]
        public string RoleChain { get; set; }

        /// <summary>
        /// <para>数据源 URI，与 DataSourceId、ModelId 三选一</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://example-bucket/data/</para>
        /// </summary>
        [NameInMap("Uri")]
        [Validation(Required=false)]
        public string Uri { get; set; }

    }

}
