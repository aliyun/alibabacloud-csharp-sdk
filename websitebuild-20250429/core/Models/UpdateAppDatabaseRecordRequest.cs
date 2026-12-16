// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class UpdateAppDatabaseRecordRequest : TeaModel {
        /// <summary>
        /// <para>The business ID of the target site. Specify a site that the current account has permissions to manage and that is initialized with standard CMS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WS20261215090000000001</para>
        /// </summary>
        [NameInMap("BizId")]
        [Validation(Required=false)]
        public string BizId { get; set; }

        /// <summary>
        /// <para>Required when modifying a record with a revision number. Use the revision returned when you read the record. If a version conflict occurs, re-read the record first.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("ExpectedRevision")]
        [Validation(Required=false)]
        public long? ExpectedRevision { get; set; }

        /// <summary>
        /// <para>The UUID of the target record.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c45ac3e8-e885-4b8f-91c9-b5b9a3103c21</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>Contains only the writable columns that need to be modified. Fields that are not specified retain their original values.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;title&quot;:&quot;Thickened recycled paper bag&quot;}</para>
        /// </summary>
        [NameInMap("Patch")]
        [Validation(Required=false)]
        public Dictionary<string, object> Patch { get; set; }

        /// <summary>
        /// <para>The name of the site content table. Use a lowercase table name. The available options depend on the operation. For example, products represents products.</para>
        /// 
        /// <b>Example:</b>
        /// <para>products</para>
        /// </summary>
        [NameInMap("Table")]
        [Validation(Required=false)]
        public string Table { get; set; }

    }

}
