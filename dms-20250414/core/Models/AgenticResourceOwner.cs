// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms20250414.Models
{
    public class AgenticResourceOwner : TeaModel {
        /// <summary>
        /// <para>实例别名，来自资源所属 Catalog 的展示属性，仅用于前端展示，与数据权限列表对齐。仅「我的资产 / 负责的资源」查询场景回填，其余场景为 null</para>
        /// 
        /// <b>Example:</b>
        /// <para>生产库</para>
        /// </summary>
        [NameInMap("CatalogAlias")]
        [Validation(Required=false)]
        public string CatalogAlias { get; set; }

        /// <summary>
        /// <para>实例数据源类型，仅用于前端展示。仅「我的资产 / 负责的资源」查询场景回填，其余场景为 null</para>
        /// 
        /// <b>Example:</b>
        /// <para>MYSQL</para>
        /// </summary>
        [NameInMap("CatalogDataSourceType")]
        [Validation(Required=false)]
        public string CatalogDataSourceType { get; set; }

        /// <summary>
        /// <para>实例环境类型，仅用于前端展示。仅「我的资产 / 负责的资源」查询场景回填，其余场景为 null</para>
        /// 
        /// <b>Example:</b>
        /// <para>prod</para>
        /// </summary>
        [NameInMap("CatalogEnvType")]
        [Validation(Required=false)]
        public string CatalogEnvType { get; set; }

        /// <summary>
        /// <para>实例 host，仅用于前端展示；内置示例数据源会脱敏为 ******。仅「我的资产 / 负责的资源」查询场景回填，其余场景为 null</para>
        /// 
        /// <b>Example:</b>
        /// <para>rm-xxxxxxxx.mysql.rds.aliyuncs.com</para>
        /// </summary>
        [NameInMap("CatalogHost")]
        [Validation(Required=false)]
        public string CatalogHost { get; set; }

        /// <summary>
        /// <para>实例 port，仅用于前端展示；内置示例数据源会脱敏为 ******。仅「我的资产 / 负责的资源」查询场景回填，其余场景为 null</para>
        /// 
        /// <b>Example:</b>
        /// <para>3306</para>
        /// </summary>
        [NameInMap("CatalogPort")]
        [Validation(Required=false)]
        public string CatalogPort { get; set; }

        /// <summary>
        /// <para>资源所属 Catalog 的 uuid</para>
        /// 
        /// <b>Example:</b>
        /// <para>mc-HZ-5d9fbt8wW4AnGZNddXg4f</para>
        /// </summary>
        [NameInMap("CatalogUuid")]
        [Validation(Required=false)]
        public string CatalogUuid { get; set; }

        /// <summary>
        /// <para>资源所属实例数据源 uuid，仅用于前端展示与实例定位，非敏感连接信息不脱敏。仅「我的资产 / 负责的资源」查询场景回填，其余场景为 null</para>
        /// 
        /// <b>Example:</b>
        /// <para>dsc-HZ-3f2b9a7c1d</para>
        /// </summary>
        [NameInMap("DataSourceUuid")]
        [Validation(Required=false)]
        public string DataSourceUuid { get; set; }

        /// <summary>
        /// <para>库限定名，仅 ResourceType=DATABASE 且下游回填时有值，便于前端直接展示。MySQL 系为库名本身，PostgreSQL / SQL Server 系为 库名.Schema 名</para>
        /// 
        /// <b>Example:</b>
        /// <para>finance.public</para>
        /// </summary>
        [NameInMap("DatabaseQualifiedName")]
        [Validation(Required=false)]
        public string DatabaseQualifiedName { get; set; }

        /// <summary>
        /// <para>库 uuid，仅 ResourceType=DATABASE 时有值</para>
        /// 
        /// <b>Example:</b>
        /// <para>md-HZ-vXR1ezNGjiDjiV13Gos1N</para>
        /// </summary>
        [NameInMap("DatabaseUuid")]
        [Validation(Required=false)]
        public string DatabaseUuid { get; set; }

        /// <summary>
        /// <para>登记该归属关系的操作人主体 id。查「我的资产」场景下游不返回该字段，为 null</para>
        /// 
        /// <b>Example:</b>
        /// <para>usr_6ieggks7zuy6gpfdmgzsjdso</para>
        /// </summary>
        [NameInMap("GrantBy")]
        [Validation(Required=false)]
        public string GrantBy { get; set; }

        /// <summary>
        /// <para>归属来源渠道。CONSOLE=控制台人工登记；其余值由系统内建归属写入。查「我的资产」场景下游不返回该字段，为 null</para>
        /// 
        /// <b>Example:</b>
        /// <para>CONSOLE</para>
        /// </summary>
        [NameInMap("GrantFrom")]
        [Validation(Required=false)]
        public string GrantFrom { get; set; }

        /// <summary>
        /// <para>Owner 主体 id（usr_ / agt_ 前缀的网关内部主体 id，非阿里云 uid）</para>
        /// 
        /// <b>Example:</b>
        /// <para>usr_wlwp5a7uruanebg5bbdqqf5n</para>
        /// </summary>
        [NameInMap("OwnerPrincipalId")]
        [Validation(Required=false)]
        public string OwnerPrincipalId { get; set; }

        /// <summary>
        /// <para>Owner 主体类型。USER=人类用户；AGENT=托管 Agent</para>
        /// 
        /// <b>Example:</b>
        /// <para>USER</para>
        /// </summary>
        [NameInMap("OwnerPrincipalType")]
        [Validation(Required=false)]
        public string OwnerPrincipalType { get; set; }

        /// <summary>
        /// <para>归属层级。INSTANCE=实例级归属（坐标只有 CatalogUuid）；DATABASE=库级归属（坐标为 CatalogUuid + DatabaseUuid）</para>
        /// 
        /// <b>Example:</b>
        /// <para>DATABASE</para>
        /// </summary>
        [NameInMap("ResourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

    }

}
