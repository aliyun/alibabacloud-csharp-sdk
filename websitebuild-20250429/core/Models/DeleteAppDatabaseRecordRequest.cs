// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class DeleteAppDatabaseRecordRequest : TeaModel {
        /// <summary>
        /// <para>The business ID of the target site. Use a site that the current account has permissions to manage and that has standard CMS initialized.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WS20261215090000000001</para>
        /// </summary>
        [NameInMap("BizId")]
        [Validation(Required=false)]
        public string BizId { get; set; }

        /// <summary>
        /// <para>Specifies whether to check reference relationships. This check is mandatory when deleting categories or single pages, and false is not allowed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("CheckReferences")]
        [Validation(Required=false)]
        public bool? CheckReferences { get; set; }

        /// <summary>
        /// <para>Required when modifying a record with a version number. Use the revision returned when reading the record. If a version conflict occurs, re-read the record first.</para>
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
        /// <para>The name of the site content table. Use lowercase table names. The available options depend on the operation. For example, products represents products.</para>
        /// 
        /// <b>Example:</b>
        /// <para>products</para>
        /// </summary>
        [NameInMap("Table")]
        [Validation(Required=false)]
        public string Table { get; set; }

    }

}
