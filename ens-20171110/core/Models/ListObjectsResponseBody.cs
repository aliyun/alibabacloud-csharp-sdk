// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ens20171110.Models
{
    public class ListObjectsResponseBody : TeaModel {
        /// <summary>
        /// <para>The name of the bucket.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("BucketName")]
        [Validation(Required=false)]
        public string BucketName { get; set; }

        /// <summary>
        /// <para>The common prefixes. If the Delimiter parameter is specified in the request, the response contains the CommonPrefixes element. This element indicates a collection of object names that share the same prefix up to the delimiter.</para>
        /// </summary>
        [NameInMap("CommonPrefixes")]
        [Validation(Required=false)]
        public List<string> CommonPrefixes { get; set; }

        /// <summary>
        /// <para>The list of object metadata.</para>
        /// </summary>
        [NameInMap("Contents")]
        [Validation(Required=false)]
        public List<ListObjectsResponseBodyContents> Contents { get; set; }
        public class ListObjectsResponseBodyContents : TeaModel {
            /// <summary>
            /// <para>The ETag that is generated when the object is created to identify the object content.</para>
            /// <list type="bullet">
            /// <item><description><para>For an object created by a PutObject request, the ETag value is the MD5 hash of the object content.</para>
            /// </description></item>
            /// <item><description><para>For an object created by other methods, the ETag value is the UUID of the object content.</para>
            /// </description></item>
            /// <item><description><para>You can use the ETag value to check whether the object content has changed. Do not use the ETag value as the MD5 hash to verify data integrity.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>5B3C1A2E053D763E1B002CC607C5****</para>
            /// </summary>
            [NameInMap("ETag")]
            [Validation(Required=false)]
            public string ETag { get; set; }

            /// <summary>
            /// <para>The name of the object.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ceshi.txt1617853706546</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The time when the object was last modified.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-04-08T03:48:47.488Z</para>
            /// </summary>
            [NameInMap("LastModified")]
            [Validation(Required=false)]
            public string LastModified { get; set; }

            /// <summary>
            /// <para>The size of the object in bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>15</para>
            /// </summary>
            [NameInMap("Size")]
            [Validation(Required=false)]
            public long? Size { get; set; }

        }

        /// <summary>
        /// <para>The continuation token used for the current listing operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test1.txt</para>
        /// </summary>
        [NameInMap("ContinuationToken")]
        [Validation(Required=false)]
        public string ContinuationToken { get; set; }

        /// <summary>
        /// <para>The character used to group object names.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/</para>
        /// </summary>
        [NameInMap("Delimiter")]
        [Validation(Required=false)]
        public string Delimiter { get; set; }

        /// <summary>
        /// <para>The encoding type used in the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>N/A</para>
        /// </summary>
        [NameInMap("EncodingType")]
        [Validation(Required=false)]
        public string EncodingType { get; set; }

        /// <summary>
        /// <para>Indicates whether the listing is truncated.</para>
        /// <list type="bullet">
        /// <item><description><para><b>false</b>: The listing is not truncated.</para>
        /// </description></item>
        /// <item><description><para><b>true</b>: The listing is truncated.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IsTruncated")]
        [Validation(Required=false)]
        public bool? IsTruncated { get; set; }

        /// <summary>
        /// <para>The number of keys returned in the current request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("KeyCount")]
        [Validation(Required=false)]
        public long? KeyCount { get; set; }

        /// <summary>
        /// <para>The starting point for the current listing.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ceshi.txt1617853707991</para>
        /// </summary>
        [NameInMap("Marker")]
        [Validation(Required=false)]
        public string Marker { get; set; }

        /// <summary>
        /// <para>The maximum number of objects to list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxKeys")]
        [Validation(Required=false)]
        public long? MaxKeys { get; set; }

        /// <summary>
        /// <para>The continuation token for the next listing.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CgJiYw--</para>
        /// </summary>
        [NameInMap("NextContinuationToken")]
        [Validation(Required=false)]
        public string NextContinuationToken { get; set; }

        /// <summary>
        /// <para>The starting point for the next listing.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ceshi.txt1617853707991</para>
        /// </summary>
        [NameInMap("NextMarker")]
        [Validation(Required=false)]
        public string NextMarker { get; set; }

        /// <summary>
        /// <para>The prefix of the current query result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b</para>
        /// </summary>
        [NameInMap("Prefix")]
        [Validation(Required=false)]
        public string Prefix { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4833C4AC-9396-458C-8F25-1D701334E560</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
