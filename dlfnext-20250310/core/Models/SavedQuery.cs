// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class SavedQuery : TeaModel {
        /// <summary>
        /// <para>归属文件夹 ID，首期仅支持空字符串，表示根目录。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("categoryId")]
        [Validation(Required=false)]
        public string CategoryId { get; set; }

        /// <summary>
        /// <para>创建时间，Unix epoch 毫秒，由服务端生成，创建后不变。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("createdAt")]
        [Validation(Required=false)]
        public long? CreatedAt { get; set; }

        /// <summary>
        /// <para>创建者阿里云 UID，由服务端从认证身份取得，创建后不变。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("createdBy")]
        [Validation(Required=false)]
        public string CreatedBy { get; set; }

        /// <summary>
        /// <para>默认 Catalog 名称，沿用 SubmitQuery；非 null 时为 1–128 个 Unicode 字符，不能全为空白，原样保存。更新时改变 Catalog 须同时提交 defaultDatabase 或 null。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("defaultCatalog")]
        [Validation(Required=false)]
        public string DefaultCatalog { get; set; }

        /// <summary>
        /// <para>默认 Database 名称；非 null 时为 1–128 个 Unicode 字符，不能全为空白。defaultCatalog 为 null 时必须为 null。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("defaultDatabase")]
        [Validation(Required=false)]
        public string DefaultDatabase { get; set; }

        /// <summary>
        /// <para>脚本 ID，格式为 sq_ 加 32 位小写十六进制 UUID。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>脚本名称；去除两端空白后为 1–128 个 Unicode 字符，不能含控制字符，允许重名。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>DLF 查询资源；提交时必须同时提供 provider、spec。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("resource")]
        [Validation(Required=false)]
        public SavedQueryResource Resource { get; set; }

        /// <summary>
        /// <para>SQL 原文，可为空字符串、DDL、DML、多条或未完成 SQL；最多 65536 个 UTF-8 字节。保存时不解析、不执行、不去除空白。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("sql")]
        [Validation(Required=false)]
        public string Sql { get; set; }

        /// <summary>
        /// <para>脚本类型，固定为 SQL。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>最后修改时间，Unix epoch 毫秒，由服务端生成。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("updatedAt")]
        [Validation(Required=false)]
        public long? UpdatedAt { get; set; }

        /// <summary>
        /// <para>最后修改者阿里云 UID，由服务端从认证身份取得。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("updatedBy")]
        [Validation(Required=false)]
        public string UpdatedBy { get; set; }

        /// <summary>
        /// <para>脚本版本；创建为 1，每次成功更新递增。更新请求携带最近读取或上次更新返回的版本。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("version")]
        [Validation(Required=false)]
        public long? Version { get; set; }

    }

}
